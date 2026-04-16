using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SPLCompiler.Lib.Parser.SLRParser
{
	public class Symbol
	{
		public Type? Type { get; init; }
		public SPLTokenType? TokenType { get; init; }

		[MemberNotNullWhen(true, nameof(TokenType))]
		[MemberNotNullWhen(false, nameof(Type))]
		public bool IsTerminal => TokenType.HasValue;

		[MemberNotNullWhen(true, nameof(Type))]
		[MemberNotNullWhen(false, nameof(TokenType))]
		public bool IsNonTerminal => Type is not null;

		public Symbol(Type type)
		{
			Type = type;
		}

		public Symbol(SPLTokenType type) 
		{
			TokenType = type;
		}

		public bool Equals(TokenOrNode other)
		{
			if (other.IsNode && IsNonTerminal) return other.AsNode().GetType().IsAssignableTo(Type);
			if (other.IsToken && IsTerminal) return Equals(other.AsToken().Type);
			return false;
		}

		public bool Equals(Symbol other)
		{
			if (other == null) return false;
			if (IsTerminal && other.IsTerminal) return TokenType == other.TokenType;
			if (IsNonTerminal && other.IsNonTerminal) return Type == other.Type;
			return false;
		}

		public static implicit operator Symbol(Type type) => new Symbol(type);
		public static implicit operator Symbol(SPLTokenType type) => new Symbol(type);
	}
}
