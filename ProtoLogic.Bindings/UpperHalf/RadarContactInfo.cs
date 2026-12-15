using System.Numerics;
using System.Runtime.CompilerServices;

namespace ProtoLogic.Bindings;

public readonly partial record struct RadarContactInfo
{
	public Vector3 Position {
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => new(x, y, z);
	}
}
