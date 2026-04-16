using SPLCompiler.Lib.Lexer;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPLCompiler.Lib.Parser.SyntaxTree
{
  public class TokenOrNode : IChild
  {
    private Node? _node;
    private SPLToken? _token;

    [MemberNotNullWhen(true, nameof(_node))]
    [MemberNotNullWhen(false, nameof(_token))]
		public bool IsNode => _node != null;

    [MemberNotNullWhen(true, nameof(_token))]
    [MemberNotNullWhen(false, nameof(_node))]
    public bool IsToken => _token != null;

    // public bool IsNull => _node == null && _token == null;

    public int Start => IsNode ? _node.Start : _token.Start;
    public int Stop => IsNode ? _node.Stop : _token.End;
    public AbstractChild WrappedObject => IsNode ? AsNode() : AsToken();

    public Node? Parent => WrappedObject?.Parent;

    public TokenOrNode(Node node)
    {
      ArgumentNullException.ThrowIfNull(node);
			_node = node;
    }

    public TokenOrNode(SPLToken token)
    {
      ArgumentNullException.ThrowIfNull(token);
      _token = token;
    }
    
    public Node AsNode()
    {
      if (IsToken)
        throw new InvalidOperationException("Tried to get token as node");

      return _node;
    }

    public SPLToken AsToken()
    {
      if (IsNode)
        throw new InvalidOperationException("Tried to get node as token");

      return _token;
    }

    public override bool Equals(object? obj)
    {
      if(obj is TokenOrNode wrapper)
        return wrapper.WrappedObject.Equals(WrappedObject);

      return base.Equals(obj);
    }

    

    public static bool operator ==(TokenOrNode a, TokenOrNode b)
    {
      if (a is null && b is null)
        return true;

      if (a is null || b is null)
        return false;

      return a.Equals(b);
    }

    public static bool operator !=(TokenOrNode a, TokenOrNode b)
    {
      if (a is null && b is null)
        return false;

      if (a is null || b is null)
        return true;

      return !a.Equals(b);
    }

    public static implicit operator TokenOrNode(Node node) => new TokenOrNode(node);
    public static implicit operator TokenOrNode(SPLToken token) => new TokenOrNode(token);

    public IEnumerable<TokenOrNode> GetSiblings() => WrappedObject.GetSiblings();

    public IEnumerable<SPLToken> GetSiblingTokens() => WrappedObject.GetSiblingTokens();

    public void AddComponent(object obj) => WrappedObject.AddComponent(obj);

    public T GetComponent<T>() => WrappedObject.GetComponent<T>();

    public TokenOrNode? GetNextSibling() => WrappedObject.GetNextSibling();

    public TokenOrNode? GetPreviousSibling() => WrappedObject.GetPreviousSibling();

    public void SetParent(Node parent) => WrappedObject.SetParent(parent);

		public override int GetHashCode()
		{
			return HashCode.Combine(_node, _token, Parent);
		}
	}
}
