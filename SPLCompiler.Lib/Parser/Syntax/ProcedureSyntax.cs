using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.Syntax.Parameter;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	internal class ProcedureSyntax : Node, IIdentifiable
	{
		public SPLToken ProcToken { get; init; }
		public SPLToken Identifier { get; init; }
		public SPLToken LParen { get; init; }
		public ParameterListSyntax ParameterList { get; init; }
		public SPLToken RParen { get; init; }
		public BlockSyntax Body { get; init; }

		public ProcedureSyntax(SPLToken procToken, SPLToken identifier, SPLToken lParen, ParameterListSyntax parameterList, SPLToken rParen, BlockSyntax body)
		{
			ProcToken=procToken;
			Identifier=identifier;
			LParen=lParen;
			ParameterList=parameterList;
			RParen=rParen;
			Body=body;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return ProcToken;
			yield return Identifier;
			yield return LParen;
			yield return ParameterList;
			yield return RParen;
			yield return Body;
		}
	}
}
