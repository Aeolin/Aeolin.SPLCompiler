using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax
{
	public class AddSubExpression : ExpressionSyntax
	{
		public ExpressionSyntax LeftExpression { get; init; }
		public SPLToken Operator { get; init; }
		public TermSyntax RightTerm { get; init; }

		public bool IsAddition => Operator.Type == SPLTokenType.OperatorAddition;
		public bool IsSubtraction => Operator.Type == SPLTokenType.OperatorSubstraction;


		public AddSubExpression(ExpressionSyntax leftExpression, SPLToken @operator, TermSyntax rightTerm)
		{
			if(@operator.Type != SPLTokenType.OperatorAddition && @operator.Type != SPLTokenType.OperatorSubstraction)
				throw new ArgumentException($"Operator must be either {SPLTokenType.OperatorAddition} or {SPLTokenType.OperatorSubstraction}, got {@operator.Type}");

			LeftExpression = leftExpression;
			Operator = @operator;
			RightTerm = rightTerm;
		}

		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return LeftExpression;
			yield return Operator;
			yield return RightTerm;
		}
	}
}
