// DO NOT MODIFY, THIS FILE IS GENERATED //
// VERSION 0.4.0 //

using System.Numerics;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;


[StructLayout(LayoutKind.Explicit, Size = 692)]
public partial struct _MainState {
	[FieldOffset(0)] public readonly Vector3 Position;
	[FieldOffset(12)] public readonly Vector3 Velocity;
	[FieldOffset(24)] public readonly Quaternion Orientation;
	[FieldOffset(40)] public readonly Vector3 AngularVelocity;
	[FieldOffset(52)] public readonly int RadarContactCount;
	[FieldOffset(56)] public unsafe fixed float GunBearing[4];
	[FieldOffset(56)] public readonly float GunBearing0;
	[FieldOffset(60)] public readonly float GunBearing1;
	[FieldOffset(64)] public readonly float GunBearing2;
	[FieldOffset(68)] public readonly float GunBearing3;
	[FieldOffset(152)] public unsafe fixed float GunElevation[4];
	[FieldOffset(152)] public readonly float GunElevation0;
	[FieldOffset(156)] public readonly float GunElevation1;
	[FieldOffset(160)] public readonly float GunElevation2;
	[FieldOffset(164)] public readonly float GunElevation3;
	[FieldOffset(244)] public unsafe fixed float GunRefireTime[4];
	[FieldOffset(244)] public readonly float GunRefireTime0;
	[FieldOffset(248)] public readonly float GunRefireTime1;
	[FieldOffset(252)] public readonly float GunRefireTime2;
	[FieldOffset(256)] public readonly float GunRefireTime3;
	[FieldOffset(336)] public unsafe fixed float GunReloadTime[4];
	[FieldOffset(336)] public readonly float GunReloadTime0;
	[FieldOffset(340)] public readonly float GunReloadTime1;
	[FieldOffset(344)] public readonly float GunReloadTime2;
	[FieldOffset(348)] public readonly float GunReloadTime3;
	[FieldOffset(428)] public unsafe fixed ushort GunMagazineCapacity[4];
	[FieldOffset(428)] public readonly ushort GunMagazineCapacity0;
	[FieldOffset(430)] public readonly ushort GunMagazineCapacity1;
	[FieldOffset(432)] public readonly ushort GunMagazineCapacity2;
	[FieldOffset(434)] public readonly ushort GunMagazineCapacity3;
	[FieldOffset(474)] public unsafe fixed ushort GunMagazineRemaining[4];
	[FieldOffset(474)] public readonly ushort GunMagazineRemaining0;
	[FieldOffset(476)] public readonly ushort GunMagazineRemaining1;
	[FieldOffset(478)] public readonly ushort GunMagazineRemaining2;
	[FieldOffset(480)] public readonly ushort GunMagazineRemaining3;
	[FieldOffset(520)] public unsafe fixed int GunAmmoType[4];
	[FieldOffset(520)] public readonly AmmoType GunAmmoType0;
	[FieldOffset(522)] public readonly AmmoType GunAmmoType1;
	[FieldOffset(524)] public readonly AmmoType GunAmmoType2;
	[FieldOffset(526)] public readonly AmmoType GunAmmoType3;
	[FieldOffset(566)] public readonly float EngineFuelAmount;
	[FieldOffset(570)] public readonly float EngineFuelCapacity;
	[FieldOffset(574)] public readonly float EngineThrottle;
	[FieldOffset(578)] public readonly float RadarNoise;
	[FieldOffset(582)] public readonly float Mass;
	[FieldOffset(586)] public readonly ushort MissileStockpile;
	[FieldOffset(588)] public unsafe fixed float MissileLauncherReloadTime[19];
	[FieldOffset(588)] public readonly float MissileLauncherReloadTime0;
	[FieldOffset(592)] public readonly float MissileLauncherReloadTime1;
	[FieldOffset(596)] public readonly float MissileLauncherReloadTime2;
	[FieldOffset(600)] public readonly float MissileLauncherReloadTime3;
	[FieldOffset(604)] public readonly float MissileLauncherReloadTime4;
	[FieldOffset(608)] public readonly float MissileLauncherReloadTime5;
	[FieldOffset(612)] public readonly float MissileLauncherReloadTime6;
	[FieldOffset(616)] public readonly float MissileLauncherReloadTime7;
	[FieldOffset(620)] public readonly float MissileLauncherReloadTime8;
	[FieldOffset(624)] public readonly float MissileLauncherReloadTime9;
	[FieldOffset(628)] public readonly float MissileLauncherReloadTime10;
	[FieldOffset(632)] public readonly float MissileLauncherReloadTime11;
	[FieldOffset(636)] public readonly float MissileLauncherReloadTime12;
	[FieldOffset(640)] public readonly float MissileLauncherReloadTime13;
	[FieldOffset(644)] public readonly float MissileLauncherReloadTime14;
	[FieldOffset(648)] public readonly float MissileLauncherReloadTime15;
	[FieldOffset(652)] public readonly float MissileLauncherReloadTime16;
	[FieldOffset(656)] public readonly float MissileLauncherReloadTime17;
	[FieldOffset(660)] public readonly float MissileLauncherReloadTime18;
	[FieldOffset(664)] public readonly float EngineThrust;
	[FieldOffset(668)] public readonly float EngineFuelConsumption;
	[FieldOffset(672)] public readonly int RadioReceiverCount;
	[FieldOffset(676)] public readonly int IsDebugging;
	[FieldOffset(680)] public readonly long VehicleId;
	[FieldOffset(688)] public readonly int HasWarhead;
}
