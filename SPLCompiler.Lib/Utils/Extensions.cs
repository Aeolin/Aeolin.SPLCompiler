using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SPLCompiler.Lib.Utils
{
	public static class Extensions
	{
		public static (string First, string Last) SplitAt(this string @string, int offest)
		{
			if (offest < 0 || offest > @string.Length)
				throw new ArgumentOutOfRangeException(nameof(offest));

			return (@string.Substring(0, offest), @string.Substring(offest));
		}

		public static string Ellipsis(this string @string, int maxLength)
		{
			if (maxLength < 0)
				throw new ArgumentOutOfRangeException(nameof(maxLength));

			if (@string.Length <= maxLength)
				return @string;

			return @string.Substring(0, maxLength) + "...";
		}
	}
}
