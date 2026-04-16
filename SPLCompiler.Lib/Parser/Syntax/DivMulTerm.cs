using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class DivMulTerm : TermSyntax
	{
		public TermSyntax LeftTerm { get; init; }
		public SPLToken Operator { get; init; }
		public TermSyntax RightTerm { get; init; }

		public bool IsMultiplication => Operator.Type == Lexer.SPLTokenType.OperatorMultiplication;
		public bool IsDivision => Operator.Type == Lexer.SPLTokenType.OperatorDivision;

		public DivMulTerm(TermSyntax leftTerm, SPLToken @operator, TermSyntax rightTerm)
		{
			if(@operator.Type != Lib.Lexer.SPLTokenType.OperatorMultiplication && @operator.Type != Lib.Lexer.SPLTokenType.OperatorDivision)
				throw new ArgumentException($"Operator must be either multiplication or division, but got {@operator.Type}");

			LeftTerm = leftTerm;
			Operator = @operator;	
			RightTerm = rightTerm;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return LeftTerm;
			yield return Operator;
			yield return RightTerm;
		}
	}
}
