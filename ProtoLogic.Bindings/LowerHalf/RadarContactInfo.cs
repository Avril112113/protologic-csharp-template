// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System.Numerics;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


/// Contact info.
[StructLayout(LayoutKind.Explicit, Size = 32)]
public readonly partial record struct RadarContactInfo {
	[FieldOffset(0)] public readonly long id;
	[FieldOffset(8)] public readonly EntityTypes type;
	[FieldOffset(12)] public readonly float signal_strength;
	[FieldOffset(16)] public readonly float x;
	[FieldOffset(20)] public readonly float y;
	[FieldOffset(24)] public readonly float z;
}
