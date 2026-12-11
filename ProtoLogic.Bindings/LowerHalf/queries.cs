// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


public static partial class Queries {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "sharedmemory_set_readaddress")]
	public static partial void SharedMemorySetReadAddress(ref _MainState addr, int size);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "read_quickstate")]
	public static partial void ReadQuickState(ref _MainState addr, int size);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "cpu_get_fuel")]
	public static partial long CpuGetFuel();

	[Obsolete]
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radar_get_contact_list")]
	public static partial int RadarGetContactList(ref RadarContactInfo dest, int destCount);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radar_get_contact_list2")]
	public static partial int RadarGetContactList2(ref RadarContactInfo dest, int destCount, int itemSize);

}
