// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


public static partial class Wasi {
	[WasmImportLinkage]
    [LibraryImport("wasi_snapshot_preview1", EntryPoint = "sched_yield")]
	public static partial int SchedYield();

}
