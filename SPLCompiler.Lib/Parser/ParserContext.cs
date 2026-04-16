using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Lexer.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Token = SPLCompiler.Lib.Lexer.SPLToken;

namespace SPLCompiler.Lib.Parser
{
	public class ParserContext
	{
		private Queue<Token> _tokens;
		/// <summary>
		/// Creates a new context for parsing a JavaSST class
		/// The context provides utility functions to check for
		/// token types and throw exceptions if they're not matching
		/// </summary>
		/// <param name="tokens">The token stream</param>
		public ParserContext(IEnumerable<Token> tokens)
		{
			_tokens = new Queue<Token>(tokens);
		}

		/// <summary>
		/// How many tokens are left in the queue
		/// </summary>
		public int TokensLeft => _tokens.Count;

		/// <summary>
		/// Peek at the current token
		/// </summary>
		public Token GetCurrentToken(bool includeWhiteSpace = false)
		{
			if (includeWhiteSpace)
			{
				return _tokens.Peek();
			}
			else
			{
				return _tokens.First(x => x.Type != SPLTokenType.Whitespace);
			}
		}

		/// <summary>
		/// Get's the next token inside the queue
		/// </summary>
		/// <returns>The next token</returns>
		public Token NextToken(bool includeWhiteSpace = false)
		{
			Token next;
			do
			{
				next = _tokens.Dequeue();
			} while (includeWhiteSpace == false && next.Type == SPLTokenType.Whitespace);
			return next;
		}

		/// <summary>
		/// Gets the next token removing it from the queue and throws and exceptions if it is not of any expected type specified by <paramref name="types"/>
		/// </summary>
		/// <param name="errorMessage">The exception message in case the Token didnt match any of the expected type</param>
		/// <param name="types">The accepted Types for the token</param>
		/// <returns>The next Token if it matches any of the given Types</returns>
		/// <exception cref="ParserException">Throws exception if the next Token's type isn't expected</exception>
		public Token NextAndValidate(string errorMessage, params SPLTokenType[] types)
		{
			var token = NextToken(types.Contains(SPLTokenType.Whitespace));
			if (types.Contains(token.Type) == false)
				throw new ParserException(token, errorMessage);

			return token;
		}

		/// <summary>
		/// Expects a stream of tokens
		/// </summary>
		/// <param name="errorMessage"></param>
		/// <param name="types"></param>
		/// <returns></returns>
		public IEnumerable<Token> NextTokensAndValidate(string errorMessage, params SPLTokenType[] types)
		{
			var tokens = new List<Token>();
			foreach (var type in types)
				tokens.Add(NextAndValidate(string.Format(errorMessage, type), type));

			return tokens;
		}

		/// <summary>
		/// Returns the Token at the front of the queue without removing it and throws and exceptions if it is not of any expected type specified by <paramref name="types"/>
		/// </summary>
		/// <param name="errorMessage">The exception message in case the Token didnt match any of the expected type</param>
		/// <param name="types">The accepted Types for the token</param>
		/// <returns>The next Token if it matches any of the given Types</returns>
		/// <exception cref="ParserException">Throws exception if the next Token's type isn't expected</exception>
		public Token PeekAndValidate(string errorMessage, params SPLTokenType[] types)
		{
			var current = GetCurrentToken(types.Contains(SPLTokenType.Whitespace));
			if (types.Contains(current.Type) == false)
				throw new ParserException(current, errorMessage);

			return current;
		}

		/// <summary>
		/// Checks if the type of the token in front of the queue is of any type given in <paramref name="types"/> 
		/// </summary>
		/// <param name="types">The types to test for</param>
		/// <returns>True if the next token's types is included in <paramref name="types"/></returns>
		public bool Is(params SPLTokenType[] types) => TokensLeft > 0 ? types.Contains(GetCurrentToken(types.Contains(SPLTokenType.Whitespace)).Type) : false;

		/// <summary>
		/// Checks if the type of the token in front of the queue is not of any type given in <paramref name="types"/> 
		/// </summary>
		/// <param name="types">The types to test for</param>
		/// <returns>True if the next token's types is not included in <paramref name="types"/></returns>
		public bool IsNot(params SPLTokenType[] types) => !Is(types);

		/// <summary>
		/// Checks if the next token's type is included in <paramref name="types"/> and removes it from the queue if the type matches
		/// </summary>
		/// <param name="types">Allowed types for the next token</param>
		/// <returns>The next token if it's type is inside <paramref name="types"/> else null</returns>
		public Token NextOptional(params SPLTokenType[] types)
		{
			if (Is(types))
				return NextToken();

			return null;
		}
	}
}
