using System.Runtime.InteropServices;

namespace ProtoLogic.Bindings;

public static partial class Radio
{
	public static int RadioRx(ref Span<ulong> buffer)
		=> RadioRx(ref MemoryMarshal.GetReference(buffer), buffer.Length);
}
