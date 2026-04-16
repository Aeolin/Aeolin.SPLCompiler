using SPLCompiler.Lib.Lexer.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Lexer
{
	public enum SPLTokenType
	{
		[Token(@"\/\/([^\n]*)[\n$]", false)]
		Comment,
		[Token(@"[\n\t ]", false)]
		Whitespace,
		[Token("boolean")]
		KeywordBoolean,
		[Token("int")]
		KeywordInt,
		[Token("array")]
		KeywordArray,
		[Token("if")]
		KeywordIf,
		[Token("else")]
		KeywordElse,
		[Token("while")]
		KeywordWhile,
		[Token("proc")]
		KeywordProc,
		[Token("type")]
		KeywordType,
		[Token("var")]
		KeywordVar,
		[Token("ref")]
		KeywordRef,
		[Token("of")]
		KeywordOf,
		[Token(":=")]
		OperatorAssignment,
		[Token("<=")]
		OperatorLessThanOrEqual,
		[Token("<")]
		OperatorLessThan,
		[Token(">=")]
		OperatorGreaterThanOrEqual,
		[Token(">")]
		OperatorGreater,
		[Token("#")]
		OperatorNotEqual,
		[Token("=")]
		OperatorEqual,
		[Token(@"\+")]
		OperatorAddition,
		[Token("-")] 
		OperatorSubstraction, 
		[Token(@"\*")] 
		OperatorMultiplication, 
		[Token(@"\/")] 
		OperatorDivision,
		[Token(";")]
		Semicolon,
		[Token(":")]
		Colon,
		[Token("0x([0-9,A-F,a-f]+)", false)]
		HexNumber,
		[Token(@"(\d+)", false)]
		Number,
		[Token(@"'(.|\\n)'", false)]
		Character,
		[Token(@"\{")]
		LCurly,
		[Token(@"\}")]
		RCurly,
		[Token(@"\(")]
		LParen,
		[Token(@"\)")]
		RParen,
		[Token(@"\[")]
		LBracket,
		[Token(@"\]")]
		RBracket,
		[Token(@"([_\w][_\w\d]*)", false)]
		Identifier
	}
}