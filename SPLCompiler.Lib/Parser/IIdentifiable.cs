using SPLCompiler.Lib.Lexer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPLCompiler.Lib.Parser
{
  internal interface IIdentifiable
  {
    public SPLToken Identifier { get; }
    public bool IsEscaped => Identifier.Value.StartsWith("@");
  }
}
