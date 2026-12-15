using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace ProtoLogic.Bindings;


public static partial class FleetDebug
{
	public static void DebugLogData(string name, string col, float value)
	{
		var nameBuf = name.Length <= 128 ? stackalloc byte[name.Length * 3] : new byte[Encoding.UTF8.GetMaxByteCount(name.Length)];
		var nameLen = Encoding.UTF8.GetBytes(name, nameBuf);

		var colBuf = col.Length <= 128 ? stackalloc byte[col.Length * 3] : new byte[Encoding.UTF8.GetMaxByteCount(col.Length)];
		var colLen = Encoding.UTF8.GetBytes(col, colBuf);

		DebugLogData(
			in MemoryMarshal.GetReference(nameBuf), nameLen,
			in MemoryMarshal.GetReference(colBuf), colLen,
			value
		);
	}

	public static void DebugLogData(byte[] name, byte[] col, float value)
		=> DebugLogData(
			in MemoryMarshal.GetReference(name), name.Length,
			in MemoryMarshal.GetReference(col), col.Length,
			value
		);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int DebugShapeSphereCreate(Vector3 position, float radius, Vector3 color)
		=> DebugShapeSphereCreate(position.X, position.Y, position.Z, radius, color.X, color.Y, color.Z);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int DebugShapeLineCreate(Vector3 position1, Vector3 position2, Vector3 color)
		=> DebugShapeLineCreate(position1.X, position1.Y, position1.Z, position2.X, position2.Y, position2.Z, color.X, color.Y, color.Z);
}
