using SPLCompiler.Lib.Lexer;

namespace SPLCompiler.Lib.Parser.SyntaxTree
{
  public interface IChild
  {
    Node? Parent { get; }
    void SetParent(Node parent);
    void AddComponent(object obj);
    T GetComponent<T>();
    IEnumerable<TokenOrNode> GetSiblings();
    IEnumerable<SPLToken> GetSiblingTokens();
    public TokenOrNode? GetNextSibling();
    public TokenOrNode? GetPreviousSibling();
  }
}