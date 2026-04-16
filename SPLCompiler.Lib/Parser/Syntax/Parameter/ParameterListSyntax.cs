using SPLCompiler.Lib.Parser.SyntaxTree;
using System;
using System.Collections.Generic;
using System.Text;

namespace SPLCompiler.Lib.Parser.Syntax.Parameter
{
	public class ParameterListSyntax : Node
	{
		protected override IEnumerable<TokenOrNode> GetChildren_Impl()
		{
			throw new NotImplementedException();
		}
	}
}
