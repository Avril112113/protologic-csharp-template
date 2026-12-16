// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


/// Control the individual weapons on this vehicle.
public static partial class Weapons {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun0_set_bearing")]
	public static partial void Gun0SetBearing(float bearing);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun0_set_elevation")]
	public static partial void Gun0SetElevation(float elevation);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun0_set_fuse")]
	public static partial void Gun0SetFuse(float fuse);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun0_trigger")]
	public static partial void Gun0Trigger();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun0_reload")]
	public static partial void Gun0Reload(AmmoType ammo);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun1_set_bearing")]
	public static partial void Gun1SetBearing(float bearing);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun1_set_elevation")]
	public static partial void Gun1SetElevation(float elevation);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun1_set_fuse")]
	public static partial void Gun1SetFuse(float fuse);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun1_trigger")]
	public static partial void Gun1Trigger();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun1_reload")]
	public static partial void Gun1Reload(AmmoType ammo);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun2_set_bearing")]
	public static partial void Gun2SetBearing(float bearing);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun2_set_elevation")]
	public static partial void Gun2SetElevation(float elevation);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun2_set_fuse")]
	public static partial void Gun2SetFuse(float fuse);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun2_trigger")]
	public static partial void Gun2Trigger();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun2_reload")]
	public static partial void Gun2Reload(AmmoType ammo);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun3_set_bearing")]
	public static partial void Gun3SetBearing(float bearing);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun3_set_elevation")]
	public static partial void Gun3SetElevation(float elevation);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun3_set_fuse")]
	public static partial void Gun3SetFuse(float fuse);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun3_trigger")]
	public static partial void Gun3Trigger();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "gun3_reload")]
	public static partial void Gun3Reload(AmmoType ammo);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_trigger")]
	public static partial void MissileLauncherTrigger(int index);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_set_enginetype")]
	public static partial void MissileLauncherSetEngineType(int index, MissileEngine engine_type);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_set_warheadtype")]
	public static partial void MissileLauncherSetWarheadType(int index, MissileWarhead warhead_type);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_set_fuelload")]
	public static partial void MissileLauncherSetFuelLoad(int index, float load);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_get_enginetype")]
	public static partial MissileEngine MissileLauncherGetEngineType(int index);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_get_warheadtype")]
	public static partial MissileWarhead MissileLauncherGetWarheadType(int index);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_get_fuelload")]
	public static partial float MissileLauncherGetFuelLoad(int index);

}
