using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SPLCompiler.Lib.Lexer.Core
{
	public class GenericToken<TToken> : AbstractChild where TToken : Enum
	{
		[NotNull]
		public TToken Type { get; init; }
		[NotNull]
		public string RawValue { get; init; }

		public int Start { get; init; }
		public int End { get; init; }
		public string? Value { get; init; }

		public bool HasConstantContent { get; init; }
	}
}
