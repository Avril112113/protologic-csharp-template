using System.Runtime.InteropServices;
using System.Text;

namespace ProtoLogic.Bindings;


public static partial class Debug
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
}
