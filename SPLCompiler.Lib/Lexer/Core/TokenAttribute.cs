using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SPLCompiler.Lib.Lexer.Core
{
	[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = true)]
	public class TokenAttribute : Attribute
	{
		public string Pattern { get; init; }
		public bool StaticValue { get; init; } = false;
		public int? Priority { get; init; } = null;
		public TokenAttribute(string pattern, bool hasValue = true)
		{
			this.Pattern = pattern;
			this.StaticValue = hasValue;
		}
	}
}
