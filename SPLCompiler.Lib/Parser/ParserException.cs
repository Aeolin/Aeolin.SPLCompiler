using SPLCompiler.Lib.Lexer;
using SPLCompiler.Lib.Lexer.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPLCompiler.Lib.Parser
{
  public class ParserException : Exception
  {
    public SPLToken token { get; init; }

    public ParserException(SPLToken token, string message) : base(message)
    {
      this.token = token;
    }

    public override string ToString()
    {
      return $"Error parsing token {token}\r\n" + base.ToString();
    }
  }
}
