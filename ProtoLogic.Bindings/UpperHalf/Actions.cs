using System.Numerics;

namespace ProtoLogic.Bindings;

public static partial class Actions
{
	public static void WheelSetTorque(Vector3 torque)
		=> WheelSetTorque(torque.X, torque.Y, torque.Z);
	
	public static int DebugShapeSphereCreate(Vector3 position, float radius, Vector3 color)
		=> DebugShapeSphereCreate(position.X, position.Y, position.Z, radius, color.X, color.Y, color.Z);

	public static int DebugShapeLineCreate(Vector3 position1, Vector3 position2, Vector3 color)
		=> DebugShapeLineCreate(position1.X, position1.Y, position1.Z, position2.X, position2.Y, position2.Z, color.X, color.Y, color.Z);
}
