namespace ProtoLogic.Bindings;

public static class Env
{
	public static readonly string? EnvType = Environment.GetEnvironmentVariable("Type");
	
	// Available when `EnvType == "Ship"`
	public static readonly string? EnvShipIndex = Environment.GetEnvironmentVariable("ShipIndex");
	public static readonly string? EnvGameMode = Environment.GetEnvironmentVariable("GameMode");
	public static readonly string? EnvTeam = Environment.GetEnvironmentVariable("Team");
	public static readonly string? EnvName = Environment.GetEnvironmentVariable("Name");
	
	// Available when `EnvType == "Missile"`
	public static readonly string? EnvEngineType = Environment.GetEnvironmentVariable("EngineType");
	public static readonly string? EnvWarheadType = Environment.GetEnvironmentVariable("WarheadType");

	
	public static readonly bool IsShip = EnvType == "Ship";
	public static readonly bool IsMissile = EnvType == "Missile";
}
