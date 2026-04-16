using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class TermExpression : ExpressionSyntax
	{
		public TermSyntax Term { get; init; }

		public TermExpression(TermSyntax term)
		{
			Term=term;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return Term;
		}
	}
}
