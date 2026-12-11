// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


public static partial class Debug {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "debug_log_data")]
	public static partial void DebugLogData(in byte namePtr, int nameLen, in byte colPtr, int colLen, float value);

}
