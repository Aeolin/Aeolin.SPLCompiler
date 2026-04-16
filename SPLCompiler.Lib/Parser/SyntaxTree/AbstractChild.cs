using SPLCompiler.Lib.Lexer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPLCompiler.Lib.Parser.SyntaxTree
{
  public abstract class AbstractChild : IChild
  {
    private readonly Dictionary<Type, object> _components = new Dictionary<Type, object>();
    public Node Parent { get; private set; }
    public void SetParent(Node parent) => Parent = parent;

    public virtual IEnumerable<TokenOrNode> GetSiblings() => Parent?.GetChildren()?.Where(x => x.IsToken || x.WrappedObject != this);
    public virtual IEnumerable<SPLToken> GetSiblingTokens() => GetSiblings()?.Where(x => x.IsToken).Select(x => x.AsToken());

    public virtual T GetComponent<T>() => (T)_components.GetValueOrDefault(typeof(T), default(T));
    public virtual void AddComponent(object obj)
    {
      _components[obj.GetType()] = obj;
    }

    public virtual void AddComponent<T>(T obj)
    {
      _components[typeof(T)] = obj;
    }

    public TokenOrNode GetNextSibling()
    {
      var siblings = GetSiblings()?.ToList();
      if (siblings == null)
        return null;
      
      var index = siblings.FindIndex(x => x.WrappedObject == this);
      return index == -1 || index == siblings.Count - 1 ? null : siblings[index + 1];
    }

    public TokenOrNode GetPreviousSibling()
    {
      var siblings = GetSiblings()?.ToList();
      if (siblings == null)
        return null;
      
      var index = siblings.FindIndex(x => x.WrappedObject == this);
      return index == -1 || index == 0 ? null : siblings[index - 1];
    }
  }
}
