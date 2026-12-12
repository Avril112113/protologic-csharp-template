// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


public static partial class QuickState {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "sharedmemory_set_readaddress")]
	public static partial void SharedMemorySetReadAddress(ref _MainState addr, int size);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "read_quickstate")]
	public static partial void ReadQuickState(ref _MainState addr, int size);

}
