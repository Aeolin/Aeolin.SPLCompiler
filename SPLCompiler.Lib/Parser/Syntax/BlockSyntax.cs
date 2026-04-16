using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class BlockSyntax : Node
	{
		public SPLToken LCurly { get; init; }
		public IReadOnlyList<StatementSyntax> Statements { get; init; }
		public SPLToken RCurly { get; init; }

		public BlockSyntax(SPLToken lCurly, IReadOnlyList<StatementSyntax> statements, SPLToken rCurly)
		{
			if(lCurly.Type != SPLTokenType.LCurly)
				throw new ArgumentException($"Expected '{{' but got {lCurly.Type}");
			if(rCurly.Type != SPLTokenType.RCurly)
				throw new ArgumentException($"Expected '}}' but got {rCurly.Type}");
			LCurly=lCurly;
			Statements=statements;
			RCurly=rCurly;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return LCurly;
			foreach(var stmt in Statements)
				yield return stmt;
			yield return RCurly;
		}
	}
}
