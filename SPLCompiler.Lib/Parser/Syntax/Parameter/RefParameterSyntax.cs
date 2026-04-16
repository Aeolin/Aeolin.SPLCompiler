using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Parser.Syntax.Types;
using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax.Parameter
{
	public class RefParameterSyntax : ParameterSyntax
	{
		public SPLToken RefToken { get; init; }

		public RefParameterSyntax(SPLToken refToken, SPLToken identifier, SPLToken colonToken, TypeSyntax type) : base(identifier, colonToken, type)
		{
			RefToken=refToken;
		}


		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			yield return RefToken;
			foreach (var item in base.GetChildren_Impl())
				yield return item;		
		}

	}
}
