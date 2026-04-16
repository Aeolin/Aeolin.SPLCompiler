using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Lexer.Core;
using SPLCompiler.Lib.Parser;
using SPLCompiler.Lib.Parser.SLRParser;
using SPLCompiler.Lib.Parser.Syntax;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System.Reflection;
using System.Text;
using System.Text.Json;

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

var tokens = lexer.Lex(text).ToList();
Console.WriteLine($"Pos | {"Type".PadRight(20)} | Value");
Console.WriteLine("----+----------------------+-----------------");
foreach (var token in tokens)
{
	if (token.Type != SPLTokenType.Whitespace)
		Console.WriteLine($"{token.Start:000} | {token.Type.ToString().PadRight(20)} | {token.Value ?? token.RawValue}");
}

var parser = new SPLParser();
var program = parser.Parse(tokens);
var astString = new StringBuilder();
PrintAst(program, astString);
Console.WriteLine(astString.ToString());

static void PrintAst(TokenOrNode tnode, StringBuilder builder, string indent = "")
{
	if (tnode.IsNode)
	{
		var node = tnode.AsNode();
		builder.Append($"{indent}{node.GetType().Name} (");
		indent += "  ";
		var children = node.GetChildren()?.ToArray();
		if (children != null)
		{
			builder.AppendLine();
			for (int i = 0; i < children.Length; i++)
			{
				PrintAst(children[i], builder, indent);
				if (i != children.Length - 1)
					builder.AppendLine(",");
				else
					builder.AppendLine();
			}
		}

		indent = indent[..^2];
		builder.Append(indent+")");
	}
	else
	{
		var token = tnode.AsToken();
		if (token.HasConstantContent)
		{
			builder.Append($"{indent}{token.Type}");
		}
		else
		{
			builder.Append($"{indent}{token.Type} [{token.Value}]");
		}
	}
}