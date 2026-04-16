using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class ProgramSyntax : Node
	{
		public StatementListSyntax Statements { get; init; }
		public ProgramSyntax(StatementListSyntax statements)
		{
			Statements = statements;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return Statements;
		}
	}
}
