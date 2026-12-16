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
	
	public static readonly float MaxCpuFuel = IsShip ? Constants.ShipMaxCpuFuel : Constants.MissileMaxCpuFuel;
	public static readonly float MinCpuFuel = IsShip ? Constants.ShipMinCpuFuel : Constants.MissileMinCpuFuel;
	public static readonly float PerTickCpuFuel = IsShip ? Constants.ShipPerTickCpuFuel : Constants.MissilePerTickCpuFuel;
	
	public static readonly float Thrust = IsShip ? Constants.SpaceShipThrust : Constants.MissileThrust;
	public static readonly float FuelCapacity = IsShip ? Constants.SpaceShipFuelCapacity : Constants.MissileFuelCapacity;
	public static readonly float FuelConsumption = IsShip ? Constants.SpaceShipFuelConsumption : Constants.MissileFuelConsumption;
	
	public static readonly float RadarMaxAngle = IsShip ? Constants.ShipRadarMaxAngle : Constants.MissileRadarMaxAngle;
	public static readonly float RadarMinAngle = IsShip ? Constants.ShipRadarMinAngle : Constants.MissileRadarMinAngle;
	public static readonly float RadarEmissionPower = IsShip ? Constants.ShipRadarEmissionPower : Constants.MissileRadarEmissionPower;
	
	public static readonly float BaseMass = IsShip ? Constants.ShipBaseMass : Constants.MissileBaseMass;
	public static readonly float WheelTorque = IsShip ? Constants.ShipWheelTorque : Constants.MissileWheelTorque;
	public static readonly float Radius = IsShip ? Constants.ShipRadius : Constants.MissileRadius;
	public static readonly float RadioReceiveQueueMaxSize = IsShip ? Constants.ShipRadioReceiveQueueMaxSize : Constants.MissileRadioReceiveQueueMaxSize;
}
