package compiler.scanner;
import compiler.utils.CompilerError;
import java_cup.runtime.Symbol;
import compiler.parser.Sym;
%%
%class Scanner
%public
%line
%cup
%column
%type Symbol
%eofval{
return symbol(Sym.EOF);
%eofval}
%{
private Symbol symbol(int type) {
return new Symbol(type, yyline + 1, yycolumn + 1);
}
private Symbol symbol(int type, Object value) {
return new Symbol(type, yyline + 1, yycolumn + 1, value);
}
%}
%%
[ \t\r\n]+ {}
"//"[^\r\n]* {}

"boolean" { return symbol(Sym.KeywordBoolean); }
"int" { return symbol(Sym.KeywordInt); }
"array" { return symbol(Sym.KeywordArray); }
"if" { return symbol(Sym.KeywordIf); }
"else" { return symbol(Sym.KeywordElse); }
"while" { return symbol(Sym.KeywordWhile); }
"proc" { return symbol(Sym.KeywordProc); }
"type" { return symbol(Sym.KeywordType); }
"var" { return symbol(Sym.KeywordVar); }
"ref" { return symbol(Sym.KeywordRef); }
"of" { return symbol(Sym.KeywordOf); }

":=" { return symbol(Sym.OperatorAssignment); }
"<=" { return symbol(Sym.OperatorLessThanOrEqual); }
">=" { return symbol(Sym.OperatorGreaterThanOrEqual); }
"<" { return symbol(Sym.OperatorLessThan); }
">" { return symbol(Sym.OperatorGreater); }
"#" { return symbol(Sym.OperatorNotEqual); }
"=" { return symbol(Sym.OperatorEqual); }
"\+" { return symbol(Sym.OperatorAddition); }
"-" { return symbol(Sym.OperatorSubtraction); }
"\*" { return symbol(Sym.OperatorMultiplication); }
"/" { return symbol(Sym.OperatorDivision); }

";" { return symbol(Sym.Semicolon); }
":" { return symbol(Sym.Colon); }

"0x"[0-9A-Fa-f]+ { return symbol(Sym.HexNumber, yytext()); }
[0-9]+ { return symbol(Sym.Number, Integer.parseInt(yytext())); }
\'([^\\\r\n]|\\n)\' { return symbol(Sym.Character, yytext()); }

"\{" { return symbol(Sym.LCurly); }
"\}" { return symbol(Sym.RCurly); }
"\(" { return symbol(Sym.LParen); }
"\)" { return symbol(Sym.RParen); }
"\[" { return symbol(Sym.LBracket); }
"\]" { return symbol(Sym.RBracket); }

[_a-zA-Z][_a-zA-Z0-9]* { return symbol(Sym.Identifier, yytext()); }

[^]
 { throw CompilerError.IllegalCharacter(yyline + 1, yycolumn + 1,
yytext().charAt(0)); }
