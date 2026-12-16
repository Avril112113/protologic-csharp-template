using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ProtoLogic.Bindings;

namespace SharpFleet;

public class Program
{
	private static Program? _instance;
	
	private static readonly Dictionary<long, (string id, string type, string signal_strength, string x, string y, string z)> ContactKeys = new(64);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static (string id, string type, string signal_strength, string x, string y, string z) GetContactKeys(long id)
	{
		ref var keys = ref CollectionsMarshal.GetValueRefOrAddDefault(ContactKeys, id, out var exists);
		if (!exists)
		{
			keys = (
				$"{id}/{MainState.VehicleId}/id",
				$"{id}/{MainState.VehicleId}/type",
				$"{id}/{MainState.VehicleId}/signal_strength",
				$"{id}/{MainState.VehicleId}/x",
				$"{id}/{MainState.VehicleId}/y",
				$"{id}/{MainState.VehicleId}/z"
			);
		}
		return keys;
	}
	
	[UnmanagedCallersOnly(EntryPoint = "tick")]
	internal static void InternalTick()
	{
		_instance ??= new Program();
		_instance.Tick();
	}
	
	private Program()
	{
		Console.WriteLine($"Hello from C#! tick={Extras.CurrentTick} warhead={MainState.HasWarhead} vid={MainState.VehicleId}  Env.IsShip={Env.IsShip} Env.IsMissile={Env.IsMissile}");
		// foreach (DictionaryEntry entry in Environment.GetEnvironmentVariables()) {
		// 	Console.WriteLine($"\t{entry}");
		// }
		
		if (Env.IsShip && Extras.CurrentTick == 0) {
			Weapons.MissileLaunchers[0].Trigger(MissileEngine.LowThrust, MissileWarhead.Flak);
		}
	}
	
	private void Tick()
	{
		Span<RadarContactInfo> contacts = stackalloc RadarContactInfo[MainState.RadarContactCount];
		Radar.RadarGetContactList2(ref MemoryMarshal.GetReference(contacts), MainState.RadarContactCount, Unsafe.SizeOf<RadarContactInfo>());

		FleetDebug.DebugLogData("radar", Cached.Format($"radar/{MainState.VehicleId}/type"), (int)(Env.IsShip ? EntityTypes.SpaceBattleShip : EntityTypes.Missile));
		FleetDebug.DebugLogData("radar", Cached.Format($"radar/{MainState.VehicleId}/x"), MainState.Position.X);
		FleetDebug.DebugLogData("radar", Cached.Format($"radar/{MainState.VehicleId}/y"), MainState.Position.Y);
		FleetDebug.DebugLogData("radar", Cached.Format($"radar/{MainState.VehicleId}/z"), MainState.Position.Z);
		
		foreach (var contact in contacts) {
			var keys = GetContactKeys(contact.id);
			FleetDebug.DebugLogData("radar", keys.id, contact.id);
			FleetDebug.DebugLogData("radar", keys.type, (int)contact.type);
			FleetDebug.DebugLogData("radar", keys.signal_strength, contact.signal_strength);
			FleetDebug.DebugLogData("radar", keys.x, contact.x);
			FleetDebug.DebugLogData("radar", keys.y, contact.y);
			FleetDebug.DebugLogData("radar", keys.z, contact.z);
		}

		if (Env.IsShip) {
			// Ship radar is mounted on the top and rotated 90 degrees, where positive is rotating to behind the ship.
			Radar.RadarTrigger(Constants.ShipRadarMaxAngle, 270, 0);
		} else {
			// Missile radars are front mounted.
			Radar.RadarTrigger(Constants.MissileRadarMaxAngle, 0, 0);
		}
		
		if (Env.IsShip) {
			var gun = Weapons.Guns[0];
			if (gun.MagazineRemaining > 0) {
				gun.Bearing = 0;
				gun.Elevation = 0;
				const AmmoType ammo = AmmoType.ArmourPiercing;
				if (gun.AmmoType != ammo) {
					Console.WriteLine($"Reloading gun {gun.GunIndex} with {ammo}");
					gun.Reload(ammo);
				} else if (gun is { ReloadTime: <= 0, RefireTime: <= 0 }) {
					Console.WriteLine($"Shooting gun {gun.GunIndex} with {ammo}");
					gun.Trigger(Constants.TurretMaxFuse);
				}
			}
		}
		
		Vehicle.EngineSetThrottle(1f);
		Vehicle.WheelSetTorque(1f, 0, 0);

		if (Env.IsShip) {
			FleetDebug.DebugLogData("perf", "tick", Extras.CurrentTick);
			FleetDebug.DebugLogData("perf", "cpu_used", Extras.UsedCpuFuel);
			FleetDebug.DebugLogData("perf", "cpu_fuel", FleetDebug.CpuGetFuel());
			FleetDebug.DebugLogData("perf", "cpu_fuel_max_tick", Constants.ShipPerTickCpuFuel);
			FleetDebug.DebugLogData("perf", "memory", GC.GetTotalMemory(false));
			FleetDebug.DebugLogData("perf", "memory_max", 20_000_000);
		}

		if (Stopwatch.GetElapsedTime(0).TotalSeconds > 30) {
			Vehicle.ShipSelfDestruct();
		}
	}
}
