using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax.Types
{
	public class TypeDefinitionSyntax : StatementSyntax, IIdentifiable
	{
		public SPLToken TypeToken { get; init; }
		public SPLToken Identifier { get; init; }
		
		public SPLToken EqualsToken { get; init; }
		public TypeSyntax Type { get; init; }

		public TypeDefinitionSyntax(SPLToken typeToken, SPLToken identifier, SPLToken equalsToken, TypeSyntax type, SPLToken semicolonToken) : base(semicolonToken)
		{
			if(identifier.Type != SPLTokenType.Identifier)
				throw new ArgumentException($"Expected identifier token, but got {identifier.Type}");

			TypeToken = typeToken;
			Identifier=identifier;
			EqualsToken = equalsToken;
			Type=type;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return TypeToken;
			yield return Identifier;
			yield return EqualsToken;
			yield return Type;
			yield return SemicolonToken;
		}
	}
}
