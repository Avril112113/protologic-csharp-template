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

	public static void GunSetBearing(int index, float bearing)
	{
		switch (index) {
			case 0: Gun0SetBearing(bearing); break;
			case 1: Gun1SetBearing(bearing); break;
			case 2: Gun2SetBearing(bearing); break;
			case 3: Gun3SetBearing(bearing); break;
			default: throw new ArgumentOutOfRangeException(nameof(index), index, null);
		}
	}
	
	public static void GunSetElevation(int index, float elevation)
	{
		switch (index) {
			case 0: Gun0SetElevation(elevation); break;
			case 1: Gun1SetElevation(elevation); break;
			case 2: Gun2SetElevation(elevation); break;
			case 3: Gun3SetElevation(elevation); break;
			default: throw new ArgumentOutOfRangeException(nameof(index), index, null);
		}
	}
	
	public static void GunSetFuse(int index, float fuse)
	{
		switch (index) {
			case 0: Gun0SetFuse(fuse); break;
			case 1: Gun1SetFuse(fuse); break;
			case 2: Gun2SetFuse(fuse); break;
			case 3: Gun3SetFuse(fuse); break;
			default: throw new ArgumentOutOfRangeException(nameof(index), index, null);
		}
	}
	
	public static void GunTrigger(int index)
	{
		switch (index) {
			case 0: Gun0Trigger(); break;
			case 1: Gun1Trigger(); break;
			case 2: Gun2Trigger(); break;
			case 3: Gun3Trigger(); break;
			default: throw new ArgumentOutOfRangeException(nameof(index), index, null);
		}
	}
	
	public static void GunReload(int index, AmmoType ammo)
	{
		switch (index) {
			case 0: Gun0Reload(ammo); break;
			case 1: Gun1Reload(ammo); break;
			case 2: Gun2Reload(ammo); break;
			case 3: Gun3Reload(ammo); break;
			default: throw new ArgumentOutOfRangeException(nameof(index), index, null);
		}
	}
}
