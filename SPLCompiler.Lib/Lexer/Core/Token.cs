using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Lexer.Core
{
	public class Token<TToken>() where TToken : Enum
	{
		public TToken Type { get; init; }
		public int Position { get; init; }
		public string RawValue { get; init; }
		public string? Value { get; init; }
	}
}
