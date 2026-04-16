using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class ConstFactor : TermSyntax
	{
		public SPLToken Factor { get; init; }

		public ConstFactor(SPLToken factor)
		{
			if (factor.Type != SPLTokenType.Number && factor.Type != SPLTokenType.HexNumber)
				throw new ArgumentException($"Factor must be either a number, hex number or identifier, but got {factor.Type}");
			Factor = factor;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return Factor;
		}
	}
}
