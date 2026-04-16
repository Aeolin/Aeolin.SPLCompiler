using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.Syntax;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser
{
	public class SPLParser
	{


		public ProgramSyntax Parse(IEnumerable<SPLToken> tokens)
		{
			var ctx = new ParserContext(tokens);
			var ast = ParseProgram(ctx);
			UpdateParents(ast);
			return ast;
		}

		protected void UpdateParents(TokenOrNode item, Node parent = null)
		{
			item.SetParent(parent);
			if (item.IsNode)
				foreach (var child in item.AsNode().GetChildren())
					UpdateParents(child, item.AsNode());
		}

		protected ProgramSyntax ParseProgram(ParserContext ctx)
		{
			var list = ParseStatementList(ctx);
			return new ProgramSyntax(list);
		}

		protected StatementListSyntax ParseStatementList(ParserContext ctx)
		{
			var list = new List<StatementSyntax>();
			while (ctx.TokensLeft > 0)
				list.Add(ParseStatementSyntax(ctx));

			return new StatementListSyntax(list);
		}

		protected StatementSyntax ParseStatementSyntax(ParserContext ctx)
		{

			return ParseAssignmentStatement(ctx);
			//var currentToken = ctx.GetCurrentToken();
			//throw new ParserException(currentToken, $"Unexpected token {currentToken} at position {currentToken.Start}");
		}

		protected AssignmentStatement ParseAssignmentStatement(ParserContext ctx)
		{
			var identifier = ctx.NextAndValidate("Expected identifier", SPLTokenType.Identifier);
			var assignment = ctx.NextAndValidate("Expected assignment operator", SPLTokenType.OperatorAssignment);
			var expression = ParseExpressionSyntax(ctx);
			var semicolon = ctx.NextAndValidate("Expected semicolon", SPLTokenType.Semicolon);
			return new AssignmentStatement(identifier, assignment, expression, semicolon);
		}

		protected ExpressionSyntax ParseExpressionSyntax(ParserContext ctx)
		{
			ExpressionSyntax expression = new TermExpression(ParseTermSyntax(ctx));
			while (ctx.Is(SPLTokenType.OperatorAddition, SPLTokenType.OperatorSubstraction))
			{
				var @operator = ctx.NextToken(false);
				var rightTerm = ParseTermSyntax(ctx);
				expression = new AddSubExpression(expression, @operator, rightTerm);
			}

			return expression;
		}

		protected TermSyntax ParseTermSyntax(ParserContext ctx)
		{
			var token = ctx.GetCurrentToken();
			TermSyntax term = token.Type switch
			{
				SPLTokenType.Identifier => new IdentifierFactor(ctx.NextToken(false)),
				SPLTokenType.Number or SPLTokenType.HexNumber => new ConstFactor(ctx.NextToken(false)),
				_ => throw new ParserException(token, $"Unexpected token {token} at position {token.Start}")
			};

			while (ctx.Is(SPLTokenType.OperatorMultiplication, SPLTokenType.OperatorDivision))
			{
				var @operator = ctx.NextToken(false);
				var rightTerm = ParseTermSyntax(ctx);
				term = new DivMulTerm(term, @operator, rightTerm);
			}


			return term;
		}
	}
}
