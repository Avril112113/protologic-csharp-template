using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ProtoLogic.Bindings;
using Debug = ProtoLogic.Bindings.Debug;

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
			Actions.MissileLauncherSetWarheadType(0, MissileWarhead.Inert);
			Actions.MissileLauncherSetEngineType(0, MissileEngine.LowThrust);
			Actions.MissileLauncherTrigger(0);
		}
	}
	
	private void Tick()
	{
		Span<RadarContactInfo> contacts = stackalloc RadarContactInfo[MainState.RadarContactCount];
		Queries.RadarGetContactList2(ref MemoryMarshal.GetReference(contacts), MainState.RadarContactCount, Unsafe.SizeOf<RadarContactInfo>());

		Debug.DebugLogData("radar", Cached.Format($"radar/{MainState.VehicleId}/type"), (int)(Env.IsShip ? EntityTypes.SpaceBattleShip : EntityTypes.Missile));
		Debug.DebugLogData("radar", Cached.Format($"radar/{MainState.VehicleId}/x"), MainState.Position.X);
		Debug.DebugLogData("radar", Cached.Format($"radar/{MainState.VehicleId}/y"), MainState.Position.Y);
		Debug.DebugLogData("radar", Cached.Format($"radar/{MainState.VehicleId}/z"), MainState.Position.Z);
		
		foreach (var contact in contacts) {
			var keys = GetContactKeys(contact.id);
			Debug.DebugLogData("radar", keys.id, contact.id);
			Debug.DebugLogData("radar", keys.type, (int)contact.type);
			Debug.DebugLogData("radar", keys.signal_strength, contact.signal_strength);
			Debug.DebugLogData("radar", keys.x, contact.x);
			Debug.DebugLogData("radar", keys.y, contact.y);
			Debug.DebugLogData("radar", keys.z, contact.z);
		}

		if (Env.IsShip) {
			Actions.RadarSetBearing(270);
			Actions.RadarSetElevation(0);
			Actions.RadarSetAngle(Constants.ShipRadarMaxAngle);
			Actions.RadarTrigger();
		} else {
			Actions.RadarSetBearing(0);
			Actions.RadarSetElevation(0);
			Actions.RadarSetAngle(Constants.MissileRadarMaxAngle);
			Actions.RadarTrigger();
		}
		
		Actions.EngineSetThrottle(1f);
		Actions.WheelSetTorque(1f, 0, 0);

		if (Env.IsShip) {
			Debug.DebugLogData("perf", "tick", Extras.CurrentTick);
			Debug.DebugLogData("perf", "cpu_used", Extras.UsedCpuFuel);
			Debug.DebugLogData("perf", "cpu_fuel", Queries.CpuGetFuel());
			Debug.DebugLogData("perf", "cpu_fuel_max_tick", Constants.ShipPerTickCpuFuel);
			Debug.DebugLogData("perf", "memory", GC.GetTotalMemory(false));
			Debug.DebugLogData("perf", "memory_max", 20_000_000);
		}

		if (Stopwatch.GetElapsedTime(0).TotalSeconds > 30) {
			Actions.ShipSelfDestruct();
		}
	}
}
