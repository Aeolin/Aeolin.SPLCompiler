using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class StatementListSyntax : Node
	{
		public IReadOnlyList<StatementSyntax> Statements { get; }
		public StatementListSyntax(IReadOnlyList<StatementSyntax> statements)
		{
			ArgumentNullException.ThrowIfNull(statements);
			Statements = statements;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl() => Statements.Select(x => new TokenOrNode(x));
	}
}
