using SPLCompiler.Lib.Utils;
using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;

namespace SPLCompiler.Lib.Lexer.Core
{
	public class Lexer<TEnum, TToken> 
		where TEnum : Enum
		where TToken : GenericToken<TEnum>, new()
	{
		private static readonly TokenPattern<TEnum>[] TokenPatterns = typeof(TEnum).GetFields(BindingFlags.Public | BindingFlags.Static)
			.Select(TokenPattern<TEnum>.OfValue)
			.OrderBy(x => x.Priority)
			.ToArray();

		public bool TryFindMatchingPattern(string source, [NotNullWhen(true)]out TokenPattern<TEnum>? matchedPattern, out int matchedLength, out string? matchedValue)
		{
			foreach (var pattern in TokenPatterns)
			{
				matchedPattern = pattern;
				if (pattern.TryMatch(source, out matchedLength, out matchedValue))
					return true;
			}

			matchedLength = default;
			matchedPattern = default;
			matchedValue = default;
			return false;
		}

		public virtual IEnumerable<TToken> Lex(string source)
		{
			source = source.ReplaceLineEndings("\n");
			int position = 0;
			while (source.Length > 0)
			{
				if (TryFindMatchingPattern(source, out var pattern, out var length, out var value) == false)
					throw new InvalidOperationException($"Unparseabe token at position {position}: \"{source.Ellipsis(20)}\"");

				(var rawValue, source) = source.SplitAt(length);

				yield return new TToken
				{
					Type = pattern.Type,
					Start = position,
					End = position + length,
					RawValue = rawValue,
					Value = value,
					HasConstantContent = pattern.HasConstantContent
				};

				position += length;
			}
		}
	}
}
