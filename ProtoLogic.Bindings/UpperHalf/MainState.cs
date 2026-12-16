using System.Runtime.CompilerServices;

namespace ProtoLogic.Bindings;

public partial class MainState
{
	// Ensure this lines up with the length of _MainState.GunXXX fixed array fields.
	public const int GunCount = 4;
	// Ensure this lines up with the length of _MainState.MissileLauncherXXX fixed array fields.
	public const int MissileLauncherCount = 19;
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GetGunBearing(int index) => index switch {
		0 => GunBearing0,
		1 => GunBearing1,
		2 => GunBearing2,
		3 => GunBearing3,
		_ => throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid gun index")
	};
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GetGunElevation(int index) => index switch {
		0 => GunElevation0,
		1 => GunElevation1,
		2 => GunElevation2,
		3 => GunElevation3,
		_ => throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid gun index")
	};
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GetGunRefireTime(int index) => index switch {
		0 => GunRefireTime0,
		1 => GunRefireTime1,
		2 => GunRefireTime2,
		3 => GunRefireTime3,
		_ => throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid gun index")
	};
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GetGunReloadTime(int index) => index switch {
		0 => GunReloadTime0,
		1 => GunReloadTime1,
		2 => GunReloadTime2,
		3 => GunReloadTime3,
		_ => throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid gun index")
	};
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ushort GetGunMagazineCapacity(int index) => index switch {
		0 => GunMagazineCapacity0,
		1 => GunMagazineCapacity1,
		2 => GunMagazineCapacity2,
		3 => GunMagazineCapacity3,
		_ => throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid gun index")
	};
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static ushort GetGunMagazineRemaining(int index) => index switch {
		0 => GunMagazineRemaining0,
		1 => GunMagazineRemaining1,
		2 => GunMagazineRemaining2,
		3 => GunMagazineRemaining3,
		_ => throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid gun index")
	};
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static AmmoType GetGunAmmoType(int index) => index switch {
		0 => GunAmmoType0,
		1 => GunAmmoType1,
		2 => GunAmmoType2,
		3 => GunAmmoType3,
		_ => throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid gun index")
	};
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float GetMissileLauncherReloadTime(int index) => index switch {
		0 => MissileLauncherReloadTime0,
		1 => MissileLauncherReloadTime1,
		2 => MissileLauncherReloadTime2,
		3 => MissileLauncherReloadTime3,
		4 => MissileLauncherReloadTime4,
		5 => MissileLauncherReloadTime5,
		6 => MissileLauncherReloadTime6,
		7 => MissileLauncherReloadTime7,
		8 => MissileLauncherReloadTime8,
		9 => MissileLauncherReloadTime9,
		10 => MissileLauncherReloadTime10,
		11 => MissileLauncherReloadTime11,
		12 => MissileLauncherReloadTime12,
		13 => MissileLauncherReloadTime13,
		14 => MissileLauncherReloadTime14,
		15 => MissileLauncherReloadTime15,
		16 => MissileLauncherReloadTime16,
		17 => MissileLauncherReloadTime17,
		18 => MissileLauncherReloadTime18,
		_ => throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid missile launcher index")
	};
}
