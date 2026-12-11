// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


public static partial class Constants {
	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_tickseconds")]
	private static partial float ConstGetTickSeconds();
	public static readonly float TickSeconds = ConstGetTickSeconds();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_fueldensity")]
	private static partial float ConstGetFuelDensity();
	public static readonly float FuelDensity = ConstGetFuelDensity();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_spaceshipthrust")]
	private static partial float ConstGetSpaceShipThrust();
	public static readonly float SpaceShipThrust = ConstGetSpaceShipThrust();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_spaceshipfuelconsumption")]
	private static partial float ConstGetSpaceShipFuelConsumption();
	public static readonly float SpaceShipFuelConsumption = ConstGetSpaceShipFuelConsumption();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_spaceshipfuelcapacity")]
	private static partial float ConstGetSpaceShipFuelCapacity();
	public static readonly float SpaceShipFuelCapacity = ConstGetSpaceShipFuelCapacity();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilethrust")]
	private static partial float ConstGetMissileThrust();
	public static readonly float MissileThrust = ConstGetMissileThrust();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilefuelconsumption")]
	private static partial float ConstGetMissileFuelConsumption();
	public static readonly float MissileFuelConsumption = ConstGetMissileFuelConsumption();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilefuelcapacity")]
	private static partial float ConstGetMissileFuelCapacity();
	public static readonly float MissileFuelCapacity = ConstGetMissileFuelCapacity();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretminelevation")]
	private static partial float ConstGetTurretMinElevation();
	public static readonly float TurretMinElevation = ConstGetTurretMinElevation();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretmaxelevation")]
	private static partial float ConstGetTurretMaxElevation();
	public static readonly float TurretMaxElevation = ConstGetTurretMaxElevation();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretelevationspeed")]
	private static partial float ConstGetTurretElevationSpeed();
	public static readonly float TurretElevationSpeed = ConstGetTurretElevationSpeed();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretbearingspeed")]
	private static partial float ConstGetTurretBearingSpeed();
	public static readonly float TurretBearingSpeed = ConstGetTurretBearingSpeed();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretminfuse")]
	private static partial float ConstGetTurretMinFuse();
	public static readonly float TurretMinFuse = ConstGetTurretMinFuse();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretmaxfuse")]
	private static partial float ConstGetTurretMaxFuse();
	public static readonly float TurretMaxFuse = ConstGetTurretMaxFuse();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretshellspeed")]
	private static partial float ConstGetTurretShellSpeed();
	public static readonly float TurretShellSpeed = ConstGetTurretShellSpeed();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretrefiretime")]
	private static partial float ConstGetTurretRefireTime();
	public static readonly float TurretRefireTime = ConstGetTurretRefireTime();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretreloadtime")]
	private static partial float ConstGetTurretReloadTime();
	public static readonly float TurretReloadTime = ConstGetTurretReloadTime();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretmagazinecapacityarmourpiercing")]
	private static partial int ConstGetTurretMagazineCapacityArmourPiercing();
	public static readonly int TurretMagazineCapacityArmourPiercing = ConstGetTurretMagazineCapacityArmourPiercing();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_turretmagazinecapacityflak")]
	private static partial int ConstGetTurretMagazineCapacityFlak();
	public static readonly int TurretMagazineCapacityFlak = ConstGetTurretMagazineCapacityFlak();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_explosionminrange")]
	private static partial float ConstGetExplosionMinRange();
	public static readonly float ExplosionMinRange = ConstGetExplosionMinRange();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_explosionexponent")]
	private static partial float ConstGetExplosionExponent();
	public static readonly float ExplosionExponent = ConstGetExplosionExponent();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_nuclearshelldamage")]
	private static partial float ConstGetNuclearShellDamage();
	public static readonly float NuclearShellDamage = ConstGetNuclearShellDamage();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_nuclearshellrange")]
	private static partial float ConstGetNuclearShellRange();
	public static readonly float NuclearShellRange = ConstGetNuclearShellRange();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_flakshelldamage")]
	private static partial float ConstGetFlakShellDamage();
	public static readonly float FlakShellDamage = ConstGetFlakShellDamage();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_flakshellrange")]
	private static partial float ConstGetFlakShellRange();
	public static readonly float FlakShellRange = ConstGetFlakShellRange();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_apshelldamage")]
	private static partial float ConstGetApShellDamage();
	public static readonly float ApShellDamage = ConstGetApShellDamage();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipmissilelaunchercount")]
	private static partial int ConstGetShipMissileLauncherCount();
	public static readonly int ShipMissileLauncherCount = ConstGetShipMissileLauncherCount();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipmissilelauncherreloadtime")]
	private static partial float ConstGetShipMissileLauncherReloadTime();
	public static readonly float ShipMissileLauncherReloadTime = ConstGetShipMissileLauncherReloadTime();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradarminangle")]
	private static partial float ConstGetMissileRadarMinAngle();
	public static readonly float MissileRadarMinAngle = ConstGetMissileRadarMinAngle();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradarmaxangle")]
	private static partial float ConstGetMissileRadarMaxAngle();
	public static readonly float MissileRadarMaxAngle = ConstGetMissileRadarMaxAngle();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradarminbearing")]
	private static partial float ConstGetMissileRadarMinBearing();
	public static readonly float MissileRadarMinBearing = ConstGetMissileRadarMinBearing();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradarmaxbearing")]
	private static partial float ConstGetMissileRadarMaxBearing();
	public static readonly float MissileRadarMaxBearing = ConstGetMissileRadarMaxBearing();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradarminelevation")]
	private static partial float ConstGetMissileRadarMinElevation();
	public static readonly float MissileRadarMinElevation = ConstGetMissileRadarMinElevation();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradarmaxelevation")]
	private static partial float ConstGetMissileRadarMaxElevation();
	public static readonly float MissileRadarMaxElevation = ConstGetMissileRadarMaxElevation();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradaremissionpower")]
	private static partial float ConstGetMissileRadarEmissionPower();
	public static readonly float MissileRadarEmissionPower = ConstGetMissileRadarEmissionPower();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilejammerpower")]
	private static partial float ConstGetMissileJammerPower();
	public static readonly float MissileJammerPower = ConstGetMissileJammerPower();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipradarminangle")]
	private static partial float ConstGetShipRadarMinAngle();
	public static readonly float ShipRadarMinAngle = ConstGetShipRadarMinAngle();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipradarmaxangle")]
	private static partial float ConstGetShipRadarMaxAngle();
	public static readonly float ShipRadarMaxAngle = ConstGetShipRadarMaxAngle();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipradaremissionpower")]
	private static partial float ConstGetShipRadarEmissionPower();
	public static readonly float ShipRadarEmissionPower = ConstGetShipRadarEmissionPower();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_radarbackgroundnoise")]
	private static partial float ConstGetRadarBackgroundNoise();
	public static readonly float RadarBackgroundNoise = ConstGetRadarBackgroundNoise();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_nuclearmissileexplosiondamage")]
	private static partial float ConstGetNuclearMissileExplosionDamage();
	public static readonly float NuclearMissileExplosionDamage = ConstGetNuclearMissileExplosionDamage();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_nuclearmissileexplosionrange")]
	private static partial float ConstGetNuclearMissileExplosionRange();
	public static readonly float NuclearMissileExplosionRange = ConstGetNuclearMissileExplosionRange();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_flakmissileexplosiondamage")]
	private static partial float ConstGetFlakMissileExplosionDamage();
	public static readonly float FlakMissileExplosionDamage = ConstGetFlakMissileExplosionDamage();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_flakmissileexplosionrange")]
	private static partial float ConstGetFlakMissileExplosionRange();
	public static readonly float FlakMissileExplosionRange = ConstGetFlakMissileExplosionRange();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipbasemass")]
	private static partial float ConstGetShipBaseMass();
	public static readonly float ShipBaseMass = ConstGetShipBaseMass();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilebasemass")]
	private static partial float ConstGetMissileBaseMass();
	public static readonly float MissileBaseMass = ConstGetMissileBaseMass();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilenuclearwarheadmass")]
	private static partial float ConstGetMissileNuclearWarheadMass();
	public static readonly float MissileNuclearWarheadMass = ConstGetMissileNuclearWarheadMass();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilejammerwarheadmass")]
	private static partial float ConstGetMissileJammerWarheadMass();
	public static readonly float MissileJammerWarheadMass = ConstGetMissileJammerWarheadMass();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileflakwarheadmass")]
	private static partial float ConstGetMissileFlakWarheadMass();
	public static readonly float MissileFlakWarheadMass = ConstGetMissileFlakWarheadMass();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilewheeltorque")]
	private static partial float ConstGetMissileWheelTorque();
	public static readonly float MissileWheelTorque = ConstGetMissileWheelTorque();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipwheeltorque")]
	private static partial float ConstGetShipWheelTorque();
	public static readonly float ShipWheelTorque = ConstGetShipWheelTorque();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipradius")]
	private static partial float ConstGetShipRadius();
	public static readonly float ShipRadius = ConstGetShipRadius();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradius")]
	private static partial float ConstGetMissileRadius();
	public static readonly float MissileRadius = ConstGetMissileRadius();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shellradius")]
	private static partial float ConstGetShellRadius();
	public static readonly float ShellRadius = ConstGetShellRadius();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipmaxcpufuel")]
	private static partial long ConstGetShipMaxCpuFuel();
	public static readonly long ShipMaxCpuFuel = ConstGetShipMaxCpuFuel();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipmincpufuel")]
	private static partial long ConstGetShipMinCpuFuel();
	public static readonly long ShipMinCpuFuel = ConstGetShipMinCpuFuel();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shippertickcpufuel")]
	private static partial long ConstGetShipPerTickCpuFuel();
	public static readonly long ShipPerTickCpuFuel = ConstGetShipPerTickCpuFuel();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilemaxcpufuel")]
	private static partial long ConstGetMissileMaxCpuFuel();
	public static readonly long MissileMaxCpuFuel = ConstGetMissileMaxCpuFuel();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilemincpufuel")]
	private static partial long ConstGetMissileMinCpuFuel();
	public static readonly long MissileMinCpuFuel = ConstGetMissileMinCpuFuel();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missilepertickcpufuel")]
	private static partial long ConstGetMissilePerTickCpuFuel();
	public static readonly long MissilePerTickCpuFuel = ConstGetMissilePerTickCpuFuel();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_wasmmemorylimit")]
	private static partial long ConstGetWasmMemoryLimit();
	public static readonly long WasmMemoryLimit = ConstGetWasmMemoryLimit();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_shipradioreceivequeuemaxsize")]
	private static partial int ConstGetShipRadioReceiveQueueMaxSize();
	public static readonly int ShipRadioReceiveQueueMaxSize = ConstGetShipRadioReceiveQueueMaxSize();

	[WasmImportLinkage]
    [LibraryImport("protologic", EntryPoint = "const_get_missileradioreceivequeuemaxsize")]
	private static partial int ConstGetMissileRadioReceiveQueueMaxSize();
	public static readonly int MissileRadioReceiveQueueMaxSize = ConstGetMissileRadioReceiveQueueMaxSize();

}
