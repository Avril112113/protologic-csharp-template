using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;

public static partial class Radio
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static int RadioRx(ref Span<ulong> buffer)
	{
		return RadioRx(
			ref MemoryMarshal.GetReference(buffer),
			buffer.Length * sizeof(ulong)
		);
	}
}
