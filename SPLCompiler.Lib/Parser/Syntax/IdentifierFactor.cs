using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class IdentifierFactor : TermSyntax, IIdentifiable
	{
		public SPLToken Identifier { get; init; }

		public IdentifierFactor(SPLToken identifier)
		{
			if (identifier.Type != SPLTokenType.Identifier)
				throw new ArgumentException($"Identifier must be of type {SPLTokenType.Identifier}, but got {identifier.Type}");

			Identifier = identifier;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return Identifier;
		}
	}
}
