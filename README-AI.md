# SharpFleetTest — C# → WebAssembly (WASI Preview 1)

C# → WASM pipeline producing **WASI Preview 1** (`wasm32-unknown-wasip1`) modules via the
dotnet/runtimelab NativeAOT-LLVM toolchain, runnable under any p1 runtime (developed
against `wasmtime` 27).

**Honest status:** the supported, documented WASI target in .NET 9/10 is Preview 2
(`wasm32-unknown-wasip2`). Preview 1 support is unofficial on current SDK/packages —
this repo takes the 10.0.0-rc.1 runtimelab toolchain and redirects it to p1
(`IlcLlvmTarget` override + removal of the `*.wit` component-type linker item in
`Directory.Build.targets`). It builds and runs correctly, but it is an **unsupported
configuration**: package upgrades may break it. The packages are pinned exactly — treat
the versions as the contract.

## Repository layout

| Path | What it is |
| --- | --- |
| `SharpFleetTest/` | The C# → wasm app (`FleetMain.cs`). Outputs a p1 command module. |
| `ProtoLogic.Bindings/` | Generated P/Invoke bindings (`net10.0`). Must emit `[WasmImportLinkage]` — see below. |
| `Directory.Build.targets` | Toolchain acquisition + the p1 overrides. Do not delete the hooks/overrides. |
| `tools/patch-wasi-module.py` | REQUIRED post-publish GC segment-size patch (see Protologic.Sim host below). |

## Requirements

- **.NET SDK 10** (`global.json` pins 10.0.x). TFMs: `net10.0` (app + bindings).
- **Internet** on first build — wasi-sdk 29.0 (~535 MB) is auto-downloaded to `~/.wasi-sdk`.
- **wasmtime ≥ 27** to run the module.

Emscripten is **not** required for wasi builds with the 10.0 toolchain (wasi-sdk clang
does the compile and the link). It is only needed for browser builds.

## Build & publish

```powershell
dotnet build                  # Debug publish (RunAotBuild publishes on build, optimized)
dotnet build -c Release       # Release publish
```

Output: `SharpFleetTest\bin\{Debug|Release}\net10.0\wasi-wasm\publish\SharpFleetTest.wasm`

**Debug forcing `Optimize=true` is intentional.** The Protologic.Sim host (Wasmtime, pooling
allocator) configures `SetLimits(instances: 1, memorySize: 20_000_000, tableElements: 1024,
tables: 16, memories: 2)` and rejects any defined table whose minimum exceeds 1024 elements at
instantiation. A plain Debug module emits a funcref table of 1920 elements and fails with
`WasmtimeException: table minimum size of 1920 elements exceeds table limits`; Debug therefore
compiles with ILC `-O` (native debug symbols still emit) plus `InvariantTimezone` (mirrors
`InvariantGlobalization`). Measured for both configurations: `table[0] = 982` (limit 1024) and
20 initial linear-memory pages (~1.31 MB, limit 20 MB). Keep `Optimize`/`InvariantTimezone`
unless you also re-verify against the host's limits.

## Run

```powershell
wasmtime run bin\Release\net10.0\wasi-wasm\publish\SharpFleetTest.wasm arg1 arg2
```

## How it works

`RuntimeIdentifier=wasi-wasm` with the workload resolver disabled
(`MSBuildEnableWorkloadResolver=false`); runtimelab packages are pinned exactly:

- `Microsoft.DotNet.ILCompiler.LLVM` **10.0.0-rc.1.26357.1** — ILC with LLVM codegen
- `runtime.wasi-wasm.…ILCompiler.LLVM` — wasi-wasm managed framework assemblies + mibc
- `runtime.win-x64.…ILCompiler.LLVM` — Windows x64 host compiler (`ilc.exe`)

Pipeline: ILC compiles to LLVM IR (`wasm32-unknown-wasip1`, overriding the package default
`wasm32-unknown-wasip2`) → wasi-sdk 29 clang compiles/links → p1 `.wasm` command module.
`Directory.Build.targets` auto-downloads wasi-sdk 29, strips the `WasmComponentTypeWit`
item that would force a wasip2 component, and sets `WASI_SDK_PATH`.

Wit/component output is removed with a `StripWasmComponentType` target hooked
`AfterTargets="SetupOSSpecificProps"`. The triple override is an evaluation-time
property — it wins over the package's unconditional assignment.

## Interop: `[WasmImportLinkage]` is mandatory

Engine-provided wasm imports (anything from `wasi_snapshot_preview1`) **must** carry
`[WasmImportLinkage]` alongside `[LibraryImport]` / `[DllImport]`, otherwise every call
throws `PlatformNotSupportedException: Lazy PInvoke resolution is not supported when targeting WebAssembly`.

```csharp
[WasmImportLinkage]                       // no arguments — marker only
[LibraryImport("wasi_snapshot_preview1", EntryPoint = "sched_yield")]
public static partial int SchedYield();
```

**The bindings generator must emit `[WasmImportLinkage]` for every wasm import.**
`wasi.cs` carries a note and a hand-added attribute; regenerating the bindings without it
reintroduces the crash. (`WasmImportLinkageAttribute` exists only in net9.0+.)

Direct-PInvoke (`<DirectPInvoke …/>`) is the alternative for engine-side definitions —
not applicable to wasi imports, which have no static implementation to link.

## Known benign warning

`wasm-ld: warning: …libSystem.Native.a(pal_errno.c.obj): undefined symbol: gai_strerror`
— `pal_errno` references `gai_strerror`, which the p1 sysroot does not export. Harmless:
no call path reaches it, and wasmtime never sees the import.

## Protologic.Sim host

The Sim instantiates the module with Wasmtime's pooling allocator
(`SetLimits(instances: 1, memorySize: 20_000_000, tableElements: 1024, tables: 16, memories: 2)`)
and drives frames by calling the exported `tick` reactor entry point (via
`[UnmanagedCallersOnly]`). `--debug true` is required for fleet `Console` output.

Verification command line:

```powershell
& 'C:/Projects/ProtoLogic/Protologic.Sim/Protologic.Terminal/bin/Debug/net10.0/Protologic.Terminal.exe' `
  --debug true -o ./sim/replay -f ".\SharpFleetTest\bin\Release\net10.0\wasi-wasm\native\SharpFleetTest.wasm" `
  ".\SharpFleetTest\bin\Release\net10.0\wasi-wasm\native\SharpFleetTest.wasm"
```

**Status (verified 2026-12-12): full battles complete at the production 20 MB cap — both
fleets, ~89.9k printed tick lines, no traps, GC stable (heap plateaus ~180 KB), from clean
`bin`/`obj`-deleted rebuilds, native and publish outputs.**

### Root cause and the required segment-size patch

The stock module cannot initialize under the 20 MB pooling cap: the workstation GC's lazy
init reserves two ~16.9 MB heap segments. The segment size is computed at runtime in
`WKS::GCHeap::Initialize` from a huge `GCConfig::GetSegmentSize()` default, with 16 MiB
boundaries baked into the computation — none of the documented `System.GC.*` knobs reach it
in this toolchain (all verified inert).

`tools/patch-wasi-module.py` (wired into the build via the `PatchWasmGcSegments` target,
which runs automatically after every `Publish`) shrinks the segment size to 2 MiB by
rewriting **only** the size computation inside `WKS::GCHeap::Initialize` and
`WKS::gc_heap::compute_memory_settings`:

- the "round up to segment boundary" sequences
  `i32.const 0xFFFFFF; add; i32.const 0xFF000000; and` →
  `i32.const 0x1FFFFF; add; i32.const 0xFFE00000; and` (5 sites), and
- the 16 MiB size operands → 2 MiB (6 sites).

**The patch must stay surgical.** The module contains many other `16777216` / `0xFFFFFF`
constants that are *not* segment sizes: bit-24 flag tests inside the GC mark/relocate paths
(`mark_object_simple1`, `mark_through_cards_*`, `relocate_*`, `ValidateObjectMember`), a
flag test in `GcAllocInternal`, and dlmalloc's internal masks. Rewriting those corrupts the
collector: the first real GC (~165 KB of cumulative allocation) mis-marks objects and
tramples memory, which surfaces as a cascade of unrelated-looking crashes — finalizer
thread-static faults (`Thread__InitializeCurrentThread` at `0xfffff04e`), `Monitor__Enter`
faults through `ConditionalWeakTable.Add`, `SharedArrayPool` TLS-bucket faults, a null
`SafeFileHandle` reaching `Sys.Write` (NRE inside the console write), and the crash
reporter failing with `Invalid module requested in enumeration` — each masked the previous
one. With the surgical patch none of those paths need stubbing: finalizers, monitors and
the shared pools all work.

The patcher asserts the expected pattern counts (5 round-up pairs + 6 size operands) and
fails the build loudly if the module layout shifts (e.g. after a toolchain upgrade), rather
than emitting a broken binary. If it ever fires, re-derive the sites from a fresh
`wasm-objdump -d` of the failing module before touching the patterns.

- No runtime knobs are required in `SharpFleetTest.csproj`; `System.GC.*` knobs were
  verified inert and none are set.
- `--env` does not change the outcome.
- Debug and Release both get the patch (the target runs after every `Publish`, and this
  project publishes on build).

## Notes & limitations

- **Unsupported upstream** — see the opening paragraph. If a package bump changes
  `Microsoft.NETCore.Native.Wasm.targets` (e.g. `_InitializeWasiSdk` disappears, or the
  `--component-type` flag becomes unconditional), this configuration needs revisiting.
  The 8.0 preview chain (`wasm32-unknown-wasi`, net8.0) is the only upstream-sanctioned p1
  build and remains available as a fallback.
- net8.0 TFM is intentionally unused here — net10.0 is the goal. Note net10.0 ref pack
  10.0.x is what the SDK supplies.
- Trimmed, self-contained, invariant globalization, no threads/SIMD guarantees.
- To switch to **WASI Preview 2** instead of p1: drop the `IlcLlvmTarget` override and the
  `StripWasmComponentType` hook (p2 is the package default), use TFM net10.0 with the same
  packages, and run the component with wasmtime ≥ 24.

## Housekeeping

- `bin/`, `obj/` are gitignored.
- `.idea/` and `Protologic/` are gitignored on purpose.
- NuGet packages come from the `dotnet-experimental` feed (see `nuget.config`); the pinned
  runtimelab packages are not on nuget.org.
