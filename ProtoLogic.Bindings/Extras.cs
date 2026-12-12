using System.Diagnostics;

namespace ProtoLogic.Bindings;

public static class Extras
{
	public static long CurrentTick => (long)Math.Ceiling(Stopwatch.GetElapsedTime(0).TotalSeconds / Constants.TickSeconds);
	
	public static long UsedCpuFuel => Constants.ShipPerTickCpuFuel - FleetDebug.CpuGetFuel();
}
