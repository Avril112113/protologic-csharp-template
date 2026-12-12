// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


public static partial class FleetDebug {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "cpu_get_fuel")]
	public static partial long CpuGetFuel();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "debug_log_data")]
	public static partial void DebugLogData(in byte namePtr, int nameLen, in byte colPtr, int colLen, float value);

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

}
