using System.Runtime.CompilerServices;

namespace SharpFleet;

// AI Generated.

/// <summary>
/// Useful for debugging without eating every bit of cpu fuel.
/// </summary>
public static class Cached
{
	// Keyed by (MethodName, LineNumber, Value) — MethodName is a short literal like "Tick"
	private readonly record struct CacheKey(string Member, int Line, long Id);

	private static readonly Dictionary<CacheKey, string> Cache = new();

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static string Format(
		ref CacheHandler handler,
		[CallerMemberName] string member = "",
		[CallerLineNumber] int line = 0)
	{
		return handler.Resolve(member, line);
	}

	[InterpolatedStringHandler]
	public ref struct CacheHandler(int literalLength, int formattedCount)
	{
		private string? _lit1 = null;
		private string? _lit2 = null;
		private long _id = 0;
		private int _litIndex = 0;

		// Simply stores the compile-time string literal references — ZERO copying or formatting!
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendLiteral(string value)
		{
			if (_litIndex == 0) _lit1 = value;
			else _lit2 = value;
			_litIndex++;
		}

		// Simply stores the raw long ID — ZERO integer-to-char formatting!
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void AppendFormatted(long value)
		{
			_id = value;
			// Ensure a trailing literal doesn't overwrite _lit1 if there was no leading literal (e.g. $"{id}/x")
			if (_litIndex == 0) _litIndex = 1;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		internal string Resolve(string member, int line)
		{
			var key = new CacheKey(member, line, _id);
			if (Cache.TryGetValue(key, out var cached))
				return cached;

			// Cache miss (runs ONCE per unique ID): now allocate & format the string
			var handler = new DefaultInterpolatedStringHandler(literalLength, formattedCount);
			if (_lit1 is not null) handler.AppendLiteral(_lit1);
			handler.AppendFormatted(_id);
			if (_lit2 is not null) handler.AppendLiteral(_lit2);

			var result = handler.ToStringAndClear();
			Cache[key] = result;
			return result;
		}
	}
}
