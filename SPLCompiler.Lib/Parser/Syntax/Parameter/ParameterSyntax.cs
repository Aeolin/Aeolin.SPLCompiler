using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.Syntax.Types;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax.Parameter
{
	public class ParameterSyntax : Node, IIdentifiable
	{
		public SPLToken Identifier { get; init; }
		public SPLToken ColonToken {  get; init; }
		public TypeSyntax Type { get; init; }

		public ParameterSyntax(SPLToken identifier, SPLToken colonToken, TypeSyntax type)
		{
			Identifier=identifier;
			ColonToken=colonToken;
			Type=type;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return Identifier;
			yield return ColonToken;
			yield return Type;
		}
	}
}
