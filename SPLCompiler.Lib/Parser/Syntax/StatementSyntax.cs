using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public abstract class StatementSyntax : Node
	{
		public SPLToken SemicolonToken { get; init; }
		public StatementSyntax(SPLToken semicolonToken)
		{
			if(semicolonToken.Type != SPLTokenType.Semicolon)
				throw new ArgumentException($"Expected semicolon token but got {semicolonToken.Type}");

			SemicolonToken = semicolonToken;
		}
	}
}
