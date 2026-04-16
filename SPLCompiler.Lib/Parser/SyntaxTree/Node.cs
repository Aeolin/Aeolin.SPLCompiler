using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace SPLCompiler.Lib.Parser.SyntaxTree
{
  public abstract class Node : AbstractChild
  {
    public int Start => GetChildren().First().Start;
    public int Stop => GetChildren().Last().Stop;

    public bool HasChildren => GetChildren().Any(); 
    public IEnumerable<TokenOrNode> GetChildren() => GetChildren_Impl().Where(x => x != null);
    public IEnumerable<Node> GetChildNodes() => GetChildren().Where(x => x.IsNode).Select(x => x.AsNode());
    protected abstract IEnumerable<TokenOrNode> GetChildren_Impl();
  }
}
