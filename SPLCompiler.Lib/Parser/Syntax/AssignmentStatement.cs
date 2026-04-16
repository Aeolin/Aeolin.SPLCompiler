using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class AssignmentStatement : StatementSyntax
	{
		public SPLToken Identifier { get; init; }
		public SPLToken Assignment { get; init; }
		public ExpressionSyntax Expression { get; init; }
		public SPLToken Semicolon { get; init; }

		public AssignmentStatement(SPLToken identifier, SPLToken assignment, ExpressionSyntax expression, SPLToken semicolon)
		{
			Identifier=identifier;
			Assignment=assignment;
			Expression=expression;
			Semicolon=semicolon;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return Identifier;
			yield return Assignment;
			yield return Expression;
			yield return Semicolon;
		}
	}
}
