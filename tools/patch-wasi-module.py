#!/usr/bin/env python3
"""
Surgical segment-sizing patch for the NativeAOT-LLVM WASI module.

WHY
---
The Protologic.Sim host caps linear memory at 20 MB (Wasmtime pooling
allocator). The stock module's workstation-GC reserves two ~16 MiB heap
segments (segment size default computed in `WKS::GCHeap::Initialize` from a
huge GCConfig default), which does not fit and aborts at runtime init
(".NET runtime failed to initialize").

The fix: shrink the GC segment size to 2 MiB by rewriting ONLY the
segment-size computation inside two GC functions:

  - `WKS::GCHeap::Initialize()`            (fn with that name)
  - `WKS::gc_heap::compute_memory_settings(...)` (fn with that name)

Each contains "round up to segment boundary" sequences

    i32.const 0xFFFFFF ; i32.add ; i32.const 0xFF000000 ; i32.and

which become

    i32.const 0x1FFFFF ; i32.add ; i32.const 0xFFE00000 ; i32.and

and size operands

    i32.const 16777216   ->   i32.const 2097152

CRITICAL: do NOT blindly replace every `16777216` in the module. Several
`i32.const 16777216 ; i32.and` sequences are BIT-FLAG tests (bit 24) in the
GC mark/relocate paths and in the allocator, and dlmalloc has its own
internal `0xFFFFFF` masks. Rewriting those corrupts the collector (mark
phase misclassifies objects -> heap/static corruption at the first GC ->
random null statics, thread-static faults, monitor faults). This script
therefore confines every rewrite to the two functions above and asserts on
the exact expected counts (5 round-up pairs + 6 size operands).

Usage:
  python tools/patch-wasi-module.py <module.wasm> [<module.wasm> ...]

Idempotent: running it against an already-patched module is a no-op (detected by the
patched patterns being present with the expected counts). A `.prepatch.bak` backup of
the pristine binary is written only when a module is actually modified. The script is
length-preserving and fails loudly if any pattern/count mismatches.
"""

import shutil
import sys

ROUND_UP_ORIG = b"\x41\xff\xff\xff\x07\x6a\x41\x80\x80\x80\x78\x71"  # 0xFFFFFF, add, 0xFF000000, and
ROUND_UP_NEW = b"\x41\xff\xff\xff\x00\x6a\x41\x80\x80\x80\x7f\x71"  # 0x1FFFFF, add, 0xFFE00000, and
SIZE_ORIG = b"\x41\x80\x80\x80\x08"  # i32.const 16777216
SIZE_NEW = b"\x41\x80\x80\x80\x01"  # i32.const 2097152

# expected per module (function 398 + 399 combined, observed in 10.0.0-rc.1 builds)
EXPECTED_ROUND_UPS = 5
EXPECTED_SIZES = 6


def rle_read(data, p):
    result = 0
    shift = 0
    while True:
        b = data[p]
        p += 1
        result |= (b & 0x7F) << shift
        if not (b & 0x80):
            break
        shift += 7
    return result, p


def parse_module(data):
    pos = 8
    imports_func = 0
    code_bounds = None
    name_map = {}
    while pos < len(data):
        sid = data[pos]
        pos += 1
        size, sc = rle_read(data, pos)
        se = sc + size
        if sid == 0:  # custom
            nmlen, sp = rle_read(data, sc)
            if data[sp:sp + nmlen].decode("utf-8", "replace") == "name":
                section = data[sc:se]
                _, p = rle_read(section, 0)
                nmlen2, start = rle_read(section, 0)
                p = start + nmlen2
                while p < len(section):
                    stype = section[p]
                    p += 1
                    ssize, p2 = rle_read(section, p)
                    end = p2 + ssize
                    if stype == 1:  # function names
                        cnt, cur = rle_read(section, p2)
                        for _ in range(cnt):
                            idx, cur = rle_read(section, cur)
                            flen, cur = rle_read(section, cur)
                            name_map[idx] = section[cur:cur + flen].decode("utf-8", "replace")
                            cur += flen
                    p = end
        elif sid == 2:  # imports
            cnt, cur = rle_read(data, sc)
            for _ in range(cnt):
                mlen, cur = rle_read(data, cur)
                cur += mlen
                flen, cur = rle_read(data, cur)
                cur += flen
                kind = data[cur]
                cur += 1
                if kind == 0x00:
                    imports_func += 1
                    _, cur = rle_read(data, cur)
                elif kind == 0x01:
                    cur += 1
                    flags, cur = rle_read(data, cur)
                    _, cur = rle_read(data, cur)
                    if flags & 1:
                        _, cur = rle_read(data, cur)
                elif kind == 0x02:
                    flags, cur = rle_read(data, cur)
                    _, cur = rle_read(data, cur)
                    if flags & 1:
                        _, cur = rle_read(data, cur)
                    if flags & 4:
                        _, cur = rle_read(data, cur)
                elif kind == 0x03:
                    cur += 2
        elif sid == 10:
            code_bounds = (sc, se)
        pos = se
    return imports_func, code_bounds, name_map


def code_entries(data, imports_func, code_bounds):
    payload, _ = code_bounds
    cnt, cur = rle_read(data, payload)
    entries = []
    i = 0
    while i < cnt:
        fsize, bstart = rle_read(data, cur)
        entries.append((imports_func + i, bstart, fsize))
        cur = bstart + fsize
        i += 1
    return entries


def find_gc_functions(name_map, entries):
    """Locate the (bstart, fsize) spans of the two GC sizing functions."""
    spans = {}
    for idx, bstart, fsize in entries:
        name = name_map.get(idx, "")
        if name.startswith("WKS::GCHeap::Initialize"):
            spans.setdefault("init", (bstart, fsize))
        elif name.startswith("WKS::gc_heap::compute_memory_settings"):
            spans.setdefault("settings", (bstart, fsize))
    missing = {"init", "settings"} - set(spans)
    if missing:
        raise RuntimeError(f"could not locate GC sizing functions: {missing}")
    return spans


def patch_file(path):
    data = open(path, "rb").read()
    original_len = len(data)

    imports_func, code_bounds, name_map = parse_module(data)
    if not name_map:
        raise RuntimeError("module has no 'name' section; cannot locate GC functions safely")
    entries = code_entries(data, imports_func, code_bounds)
    spans = find_gc_functions(name_map, entries)

    total_round_ups = 0
    total_sizes = 0
    total_round_ups_new = 0
    total_sizes_new = 0
    per_fn = []
    for label, (bstart, fsize) in sorted(spans.items()):
        body = data[bstart:bstart + fsize]
        ru = body.count(ROUND_UP_ORIG)
        sz = body.count(SIZE_ORIG)
        ru_new = body.count(ROUND_UP_NEW)
        sz_new = body.count(SIZE_NEW)
        per_fn.append((label, ru, sz))
        total_round_ups += ru
        total_sizes += sz
        total_round_ups_new += ru_new
        total_sizes_new += sz_new

    if total_round_ups == 0 and total_sizes == 0:
        if total_round_ups_new == EXPECTED_ROUND_UPS and total_sizes_new == EXPECTED_SIZES:
            print(f"  already patched ({total_round_ups_new} round-up pairs, "
                  f"{total_sizes_new} size operands present as 2 MiB); nothing to do")
            return
        raise RuntimeError(
            "GC sizing functions found but contain neither the original 16 MiB patterns "
            f"nor the expected {EXPECTED_ROUND_UPS}+{EXPECTED_SIZES} patched ones "
            f"(found {total_round_ups_new}+{total_sizes_new}). Module layout changed — "
            "re-derive the patterns from a fresh 'wasm-objdump -d' before patching.")

    for label, ru, sz in per_fn:
        print(f"  {label}: {ru} round-up pairs, {sz} size operands")
    if total_round_ups != EXPECTED_ROUND_UPS:
        raise RuntimeError(f"expected {EXPECTED_ROUND_UPS} round-up pairs, found {total_round_ups}")
    if total_sizes != EXPECTED_SIZES:
        raise RuntimeError(f"expected {EXPECTED_SIZES} size operands, found {total_sizes}")

    # backup only when we are about to modify, so the pristine pre-patch binary survives
    # repeated incremental builds
    shutil.copy2(path, path + ".prepatch.bak")

    for label, (bstart, fsize) in sorted(spans.items()):
        body = bytearray(data[bstart:bstart + fsize])
        body = body.replace(ROUND_UP_ORIG, ROUND_UP_NEW)
        body = body.replace(SIZE_ORIG, SIZE_NEW)
        assert body.count(SIZE_ORIG) == 0
        assert body.count(b"\x41\x80\x80\x80\x78") == 0
        assert body.count(b"\x41\xff\xff\xff\x07") == 0
        data = data[:bstart] + bytes(body) + data[bstart + fsize:]

    if len(data) != original_len:
        raise RuntimeError("patch changed module length")

    open(path, "wb").write(data)
    print(f"  total: {total_round_ups} round-up pairs + {total_sizes} size operands patched")
    print(f"  backup: {path}.prepatch.bak")


def main():
    if len(sys.argv) < 2:
        print(__doc__)
        return 2
    failed = []
    for path in sys.argv[1:]:
        print(f"patching {path}")
        try:
            patch_file(path)
        except Exception as exc:
            print(f"  FAILED: {exc}")
            failed.append(path)
    if failed:
        print(f"\n{len(failed)} file(s) failed")
        return 1
    print("done")
    return 0


if __name__ == "__main__":
    sys.exit(main())
