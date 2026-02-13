using SPLCompiler.Lib.Lexer.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Lexer
{
	public sealed class SPLToken : Token<SPLTokenType> { }
	public class SPLLexer : Lexer<SPLTokenType, SPLToken>
	{
	}
}
