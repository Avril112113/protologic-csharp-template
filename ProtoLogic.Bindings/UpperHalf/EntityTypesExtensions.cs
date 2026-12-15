using System.Runtime.CompilerServices;

namespace ProtoLogic.Bindings;


public static class EntityTypesExtensions
{
	extension(EntityTypes type)
	{
		public bool IsShell {
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => type is EntityTypes.APShell or EntityTypes.FlakShell or EntityTypes.NuclearShell;
		}
	}
}
