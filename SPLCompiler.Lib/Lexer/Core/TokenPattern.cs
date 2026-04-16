using System.Reflection;
using System.Text.RegularExpressions;

namespace SPLCompiler.Lib.Lexer.Core
{
	public record TokenPattern<TType>(TType Type, Regex Regex, int Priority, bool HasConstantContent) where TType : Enum
	{
		public static TokenPattern<TType> OfValue(FieldInfo field)
		{
			if (field.DeclaringType != typeof(TType))
				throw new ArgumentException($"Field {field.Name} does not belong to enum {typeof(TType).Name}");

			var attribute = field.GetCustomAttribute<TokenAttribute>();
			ArgumentNullException.ThrowIfNull(attribute);
			var type = (TType)field.GetValue(null)!;
			var pattern = new Regex($"^{attribute.Pattern}", RegexOptions.Compiled);
			var priority = attribute.Priority ?? (int)field.GetValue(null)!;
			return new TokenPattern<TType>(type, pattern, priority, attribute.StaticValue);
		}

		public bool TryMatch(string @string, out int matchedLength, out string? value)
		{
			var match = Regex.Match(@string);
			if (match.Success)
			{
				matchedLength = match.Length;
				value = match.Groups.Count > 1 ? match.Groups[1].Value : null;
				return true;
			}
			else
			{
				matchedLength = 0;
				value = null;
				return false;
			}
		}
	}
}
