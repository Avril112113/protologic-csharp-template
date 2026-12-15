using System.Numerics;
using System.Runtime.CompilerServices;

namespace ProtoLogic.Bindings;

public static partial class Vehicle
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void WheelSetTorque(Vector3 torque)
		=> WheelSetTorque(torque.X, torque.Y, torque.Z);
}
