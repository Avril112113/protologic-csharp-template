// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System.Numerics;
using System.Runtime.CompilerServices;

namespace ProtoLogic.Bindings;


public static partial class MainState {
	private static _MainState _data;
	public static ref _MainState Data {
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => ref _data;
	}

	static MainState() {
		QuickState.SharedMemorySetReadAddress(ref _data, Unsafe.SizeOf<_MainState>());
	}

	public static Vector3 Position => _data.Position;
	public static Vector3 Velocity => _data.Velocity;
	public static Quaternion Orientation => _data.Orientation;
	public static Vector3 AngularVelocity => _data.AngularVelocity;
	public static int RadarContactCount => _data.RadarContactCount;
	public static float GunBearing0 => _data.GunBearing0;
	public static float GunBearing1 => _data.GunBearing1;
	public static float GunBearing2 => _data.GunBearing2;
	public static float GunBearing3 => _data.GunBearing3;
	public static float GunElevation0 => _data.GunElevation0;
	public static float GunElevation1 => _data.GunElevation1;
	public static float GunElevation2 => _data.GunElevation2;
	public static float GunElevation3 => _data.GunElevation3;
	public static float GunRefireTime0 => _data.GunRefireTime0;
	public static float GunRefireTime1 => _data.GunRefireTime1;
	public static float GunRefireTime2 => _data.GunRefireTime2;
	public static float GunRefireTime3 => _data.GunRefireTime3;
	public static float GunReloadTime0 => _data.GunReloadTime0;
	public static float GunReloadTime1 => _data.GunReloadTime1;
	public static float GunReloadTime2 => _data.GunReloadTime2;
	public static float GunReloadTime3 => _data.GunReloadTime3;
	public static ushort GunMagazineCapacity0 => _data.GunMagazineCapacity0;
	public static ushort GunMagazineCapacity1 => _data.GunMagazineCapacity1;
	public static ushort GunMagazineCapacity2 => _data.GunMagazineCapacity2;
	public static ushort GunMagazineCapacity3 => _data.GunMagazineCapacity3;
	public static ushort GunMagazineRemaining0 => _data.GunMagazineRemaining0;
	public static ushort GunMagazineRemaining1 => _data.GunMagazineRemaining1;
	public static ushort GunMagazineRemaining2 => _data.GunMagazineRemaining2;
	public static ushort GunMagazineRemaining3 => _data.GunMagazineRemaining3;
	public static AmmoType GunAmmoType0 => _data.GunAmmoType0;
	public static AmmoType GunAmmoType1 => _data.GunAmmoType1;
	public static AmmoType GunAmmoType2 => _data.GunAmmoType2;
	public static AmmoType GunAmmoType3 => _data.GunAmmoType3;
	public static float EngineFuelAmount => _data.EngineFuelAmount;
	public static float EngineFuelCapacity => _data.EngineFuelCapacity;
	public static float EngineThrottle => _data.EngineThrottle;
	public static float RadarNoise => _data.RadarNoise;
	public static float Mass => _data.Mass;
	public static ushort MissileStockpile => _data.MissileStockpile;
	public static float MissileLauncherReloadTime0 => _data.MissileLauncherReloadTime0;
	public static float MissileLauncherReloadTime1 => _data.MissileLauncherReloadTime1;
	public static float MissileLauncherReloadTime2 => _data.MissileLauncherReloadTime2;
	public static float MissileLauncherReloadTime3 => _data.MissileLauncherReloadTime3;
	public static float MissileLauncherReloadTime4 => _data.MissileLauncherReloadTime4;
	public static float MissileLauncherReloadTime5 => _data.MissileLauncherReloadTime5;
	public static float MissileLauncherReloadTime6 => _data.MissileLauncherReloadTime6;
	public static float MissileLauncherReloadTime7 => _data.MissileLauncherReloadTime7;
	public static float MissileLauncherReloadTime8 => _data.MissileLauncherReloadTime8;
	public static float MissileLauncherReloadTime9 => _data.MissileLauncherReloadTime9;
	public static float MissileLauncherReloadTime10 => _data.MissileLauncherReloadTime10;
	public static float MissileLauncherReloadTime11 => _data.MissileLauncherReloadTime11;
	public static float MissileLauncherReloadTime12 => _data.MissileLauncherReloadTime12;
	public static float MissileLauncherReloadTime13 => _data.MissileLauncherReloadTime13;
	public static float MissileLauncherReloadTime14 => _data.MissileLauncherReloadTime14;
	public static float MissileLauncherReloadTime15 => _data.MissileLauncherReloadTime15;
	public static float MissileLauncherReloadTime16 => _data.MissileLauncherReloadTime16;
	public static float MissileLauncherReloadTime17 => _data.MissileLauncherReloadTime17;
	public static float MissileLauncherReloadTime18 => _data.MissileLauncherReloadTime18;
	public static float EngineThrust => _data.EngineThrust;
	public static float EngineFuelConsumption => _data.EngineFuelConsumption;
	public static int RadioReceiverCount => _data.RadioReceiverCount;
	public static int IsDebugging => _data.IsDebugging;
	public static long VehicleId => _data.VehicleId;
	public static int HasWarhead => _data.HasWarhead;
}
