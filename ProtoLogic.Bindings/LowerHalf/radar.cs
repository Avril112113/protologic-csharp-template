// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


/// Used to communicate between Ships and Missiles.
public static partial class Radar {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radar_set_angle")]
	public static partial void RadarSetAngle(float angle);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radar_set_bearing")]
	public static partial void RadarSetBearing(float bearing);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radar_set_elevation")]
	public static partial void RadarSetElevation(float elevation);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radar_trigger")]
	public static partial void RadarTrigger();

	[Obsolete]
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radar_get_contact_list")]
	public static partial int RadarGetContactList(ref RadarContactInfo dest, int destCount);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "radar_get_contact_list2")]
	public static partial int RadarGetContactList2(ref RadarContactInfo dest, int destCount, int itemSize);

}
