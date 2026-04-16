using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax.Types
{
	public class NamedType : TypeSyntax, IIdentifiable
	{
		public SPLToken Identifier { get; init; }

		public NamedType(SPLToken identifier)
		{
			if(identifier.Type != SPLTokenType.Identifier)
				throw new ArgumentException($"Expected identifier token but got {identifier.Type}");

			Identifier = identifier;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return Identifier;
		}
	}
}
