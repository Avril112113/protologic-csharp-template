// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


/// Functions for making the vehicle do something, like movement, warhead arming or self destruction.
public static partial class Vehicle {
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
    [LibraryImport("protologic", EntryPoint = "warhead_arm")]
	public static partial void WarheadArm();

}
