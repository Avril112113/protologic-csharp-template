// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


/// All functions related to "doing" stuff.
public static partial class Actions {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "ship_self_destruct")]
	public static partial void ShipSelfDestruct();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "engine_set_throttle")]
	public static partial void EngineSetThrottle(float throttle);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "wheel_set_torque")]
	public static partial void WheelSetTorque(float x, float y, float z);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "runninglight_set_state")]
	public static partial void RunninglightSetState(int state);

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
    [LibraryImport("protologic", EntryPoint = "debug_shape_sphere_create")]
	public static partial int DebugShapeSphereCreate(float x, float y, float z, float radius, float r, float g, float b);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "debug_shape_line_create")]
	public static partial int DebugShapeLineCreate(float x1, float y1, float z1, float x2, float y2, float z2, float r, float g, float b);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "debug_shape_destroy")]
	public static partial void DebugShapeDestroy(int id);

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "debug_pause")]
	public static partial void DebugPause();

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
	public static partial int MissileLauncherGetEngineType();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_get_warheadtype")]
	public static partial int MissileLauncherGetWarheadType();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "missilelauncher_get_fuelload")]
	public static partial float MissileLauncherGetFuelLoad();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "warhead_arm")]
	public static partial void WarheadArm();

}
