using System.Numerics;

namespace ProtoLogic.Bindings;

public static partial class Vehicle
{
	public static void WheelSetTorque(Vector3 torque)
		=> WheelSetTorque(torque.X, torque.Y, torque.Z);
}
