using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Lexer.Core;
using System.Reflection;

Console.Write("File: ");
var file = Console.ReadLine();
ArgumentNullException.ThrowIfNull(file);
if (file.StartsWith('"') && file.EndsWith('"'))
	file = file[1..^1];

var text = File.ReadAllText(file);
var lexer = new SPLLexer();

HashSet<SPLTokenType> StaticTokenTypes = typeof(SPLTokenType)
	.GetFields(BindingFlags.Public|BindingFlags.Static)
	.Where(f => f.GetCustomAttribute<TokenAttribute>()?.StaticValue == true)
	.Select(x => (SPLTokenType)x.GetValue(null)!)
	.ToHashSet();

Console.WriteLine($"Pos | {"Type".PadRight(20)} | Value");
Console.WriteLine("----+----------------------+-----------------");
foreach (var token in lexer.Lex(text))
{
	if (token.Type != SPLTokenType.Whitespace)
		Console.WriteLine($"{token.Position:000} | {token.Type.ToString().PadRight(20)} | {token.Value ?? token.RawValue}");
}