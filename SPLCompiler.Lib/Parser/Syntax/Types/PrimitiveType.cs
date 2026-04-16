using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax.Types
{
	public class PrimitiveType : TypeSyntax
	{
		public SPLToken Type { get; init; }

		public PrimitiveType(SPLToken type)
		{
			if (type.Type != SPLTokenType.KeywordBoolean && type.Type != SPLTokenType.KeywordInt)
				throw new ArgumentException($"Type must be either int or boolean, but got {type.Type}");

			Type=type;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return Type;
		}
	}
}
