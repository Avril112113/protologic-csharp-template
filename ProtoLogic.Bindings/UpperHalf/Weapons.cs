using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace ProtoLogic.Bindings;

public static partial class Weapons
{
	public static GunsIndexer Guns => new();
	public static MissileLauncherIndexer MissileLaunchers => new();
	
#region Gun Methods
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GunSetBearing(int index, float bearing)
	{
		switch (index) {
			case 0: Gun0SetBearing(bearing); break;
			case 1: Gun1SetBearing(bearing); break;
			case 2: Gun2SetBearing(bearing); break;
			case 3: Gun3SetBearing(bearing); break;
			default: ThrowInvalidGunIndex(index); break;
		}
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GunSetElevation(int index, float elevation)
	{
		switch (index) {
			case 0: Gun0SetElevation(elevation); break;
			case 1: Gun1SetElevation(elevation); break;
			case 2: Gun2SetElevation(elevation); break;
			case 3: Gun3SetElevation(elevation); break;
			default: ThrowInvalidGunIndex(index); break;
		}
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GunSetFuse(int index, float fuse)
	{
		switch (index) {
			case 0: Gun0SetFuse(fuse); break;
			case 1: Gun1SetFuse(fuse); break;
			case 2: Gun2SetFuse(fuse); break;
			case 3: Gun3SetFuse(fuse); break;
			default: ThrowInvalidGunIndex(index); break;
		}
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GunTrigger(int index)
	{
		switch (index) {
			case 0: Gun0Trigger(); break;
			case 1: Gun1Trigger(); break;
			case 2: Gun2Trigger(); break;
			case 3: Gun3Trigger(); break;
			default: ThrowInvalidGunIndex(index); break;
		}
	}
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void GunReload(int index, AmmoType ammo)
	{
		switch (index) {
			case 0: Gun0Reload(ammo); break;
			case 1: Gun1Reload(ammo); break;
			case 2: Gun2Reload(ammo); break;
			case 3: Gun3Reload(ammo); break;
			default: ThrowInvalidGunIndex(index); break;
		}
	}
#endregion Gun Methods

	[DoesNotReturn]
	private static void ThrowInvalidGunIndex(int index) =>
		throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid gun index");
		
	[DoesNotReturn]
	private static void ThrowInvalidLauncherIndex(int index) =>
		throw new ArgumentOutOfRangeException(nameof(index), index, "Invalid launcher index");

	public readonly struct GunsIndexer
	{
		public Gun this[int index] => new(index);

		public int Count {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => MainState.GunCount;
		}
	}
	
	public readonly record struct Gun
	{
		public readonly int GunIndex;
		
		public Gun(int gunIndex)
		{
			if ((uint)gunIndex >= MainState.GunCount)
				ThrowInvalidGunIndex(gunIndex);
			
			GunIndex = gunIndex;
		}

		public float Bearing {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get {
				unsafe { return MainState.Data.GunBearing[GunIndex]; }
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set => GunSetBearing(GunIndex, value);
		}

		public float Elevation {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get {
				unsafe { return MainState.Data.GunElevation[GunIndex]; }
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set => GunSetElevation(GunIndex, value);
		}

		public float RefireTime {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get {
				unsafe { return MainState.Data.GunRefireTime[GunIndex]; }
			}
		}

		public float ReloadTime {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get {
				unsafe { return MainState.Data.GunReloadTime[GunIndex]; }
			}
		}

		public float MagazineCapacity {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get {
				unsafe { return MainState.Data.GunMagazineCapacity[GunIndex]; }
			}
		}

		public float MagazineRemaining {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get {
				unsafe { return MainState.Data.GunMagazineRemaining[GunIndex]; }
			}
		}

		public AmmoType AmmoType {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get {
				unsafe { return (AmmoType)MainState.Data.GunAmmoType[GunIndex]; }
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Reload(AmmoType ammo)
			=> GunReload(GunIndex, ammo);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Trigger(float fuse)
		{
			GunSetFuse(GunIndex, fuse);
			GunTrigger(GunIndex);
		}
	}
	
	public readonly struct MissileLauncherIndexer
	{
		public MissileLauncher this[int index] => new(index);

		public int Count {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => MainState.MissileLauncherCount;
		}
	}

	public readonly record struct MissileLauncher
	{
		public readonly int LauncherIndex;
		
		public MissileLauncher(int launcherIndex)
		{
			if ((uint)launcherIndex >= MainState.MissileLauncherCount)
				ThrowInvalidLauncherIndex(launcherIndex);
			
			LauncherIndex = launcherIndex;
		}

		public float ReloadTime {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get {
				unsafe { return MainState.Data.MissileLauncherReloadTime[LauncherIndex]; }
			}
		}

		public MissileEngine EngineType {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => MissileLauncherGetEngineType(LauncherIndex);
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set => MissileLauncherSetEngineType(LauncherIndex, value);
		}

		public MissileWarhead WarheadType {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => MissileLauncherGetWarheadType(LauncherIndex);
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set => MissileLauncherSetWarheadType(LauncherIndex, value);
		}

		public float FuelLoad {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => MissileLauncherGetFuelLoad(LauncherIndex);
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set => MissileLauncherSetFuelLoad(LauncherIndex, value);
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Trigger()
			=> MissileLauncherTrigger(LauncherIndex);

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Trigger(MissileEngine engine, MissileWarhead warhead, float fuelLoad = 1f)
		{
			MissileLauncherSetEngineType(LauncherIndex, engine);
			MissileLauncherSetWarheadType(LauncherIndex, warhead);
			MissileLauncherSetFuelLoad(LauncherIndex, fuelLoad);
			MissileLauncherTrigger(LauncherIndex);
		}
	}
}
