namespace ProtoLogic.Bindings;

public static partial class Radar
{
	public static void RadarTrigger(float angle, float bearing, float elevation)
	{
		RadarSetAngle(angle);
		RadarSetBearing(bearing);
		RadarSetElevation(elevation);
		RadarTrigger();
	}
}
