using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.Syntax.Types;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class VariableDeclarationSyntax : StatementSyntax, IIdentifiable
	{
		public SPLToken VarToken { get; init; }
		public SPLToken Identifier { get; init; }
		public SPLToken ColonToken { get; init; }
		public TypeSyntax Type { get; init; }

		public VariableDeclarationSyntax(SPLToken varToken, SPLToken identifier, SPLToken colonToken, TypeSyntax type, SPLToken semicolonToken) : base(semicolonToken)
		{
			VarToken=varToken;
			Identifier=identifier;
			ColonToken=colonToken;
			Type=type;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return VarToken;
			yield return Identifier;
			yield return ColonToken;
			yield return Type;
			yield return SemicolonToken;
		}
	}
}
