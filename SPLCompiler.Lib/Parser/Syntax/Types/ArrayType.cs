using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax.Types
{
	public class ArrayType : TypeSyntax
	{
		public SPLToken ArrayToken { get; set; }
		public SPLToken LeftBracket { get; set; }
		public SPLToken ArraySize { get; set; }
		public SPLToken RightBracket { get; set; }
		public SPLToken OfToken { get; set; }
		public TypeSyntax ElementType { get; set; }

		private void ThrowIfUnequal(SPLToken token, params SPLTokenType[] expectedTypes)
		{
			if (Array.IndexOf(expectedTypes, token.Type) < 0)
				throw new ArgumentException($"Expected one of {string.Join(", ", expectedTypes)} tokens but got {token.Type}");
		}

		public ArrayType(SPLToken arrayToken, SPLToken leftBracket, SPLToken arraySize, SPLToken rightBracket, SPLToken ofToken, TypeSyntax elementType)
		{
			ThrowIfUnequal(arrayToken, SPLTokenType.KeywordArray);
			ArrayToken = arrayToken;
			ThrowIfUnequal(leftBracket, SPLTokenType.LBracket);
			LeftBracket = leftBracket;
			ThrowIfUnequal(arraySize, SPLTokenType.Number, SPLTokenType.HexNumber);
			ArraySize = arraySize;
			ThrowIfUnequal(rightBracket, SPLTokenType.RBracket);
			RightBracket = rightBracket;
			ThrowIfUnequal(ofToken, SPLTokenType.KeywordOf);
			OfToken = ofToken;
			ElementType = elementType;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return ArrayToken;
			yield return LeftBracket;
			yield return ArraySize;
			yield return RightBracket;
			yield return OfToken;
			yield return ElementType;
		}
	}
}
