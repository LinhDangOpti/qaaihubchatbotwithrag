using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Ericsson.Core;
using static Ericsson.Core.Global;

namespace Ericsson.Website.Extensions
{
    public static class StringExtensions
    {
		public static string GetScriptSafeIdentifier(this string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}

			var allowedChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890-".ToCharArray();

			var output = new StringBuilder();
			foreach (var item in text)
			{
				switch (item)
				{
					case 'å':
						output.Append("ao");
						break;
					case 'ä':
						output.Append("ae");
						break;
					case 'ö':
						output.Append("oe");
						break;
					case 'Å':
						output.Append("AO");
						break;
					case 'Ä':
						output.Append("AE");
						break;
					case 'Ö':
						output.Append("OE");
						break;
					default:
						if (allowedChars.Contains(item))
							output.Append(item);
						break;
				}
			}

			return output.ToString().ToLower();
		}

        public static string RemoveImageLinks(this string msg)
		{
			if (!string.IsNullOrWhiteSpace(msg))
			{
				var reg = new Regex(ImageRegExPattern, RegexOptions.IgnoreCase);
				return reg.Replace(msg, string.Empty);
			}

			return msg;
		}

		/// <summary>
		/// Parses the identifier list to list of integer values.
		/// </summary>
		/// <param name="input">The input string.</param>
		public static IEnumerable<int> ParseIdList(this string input)
		{
			if (!string.IsNullOrWhiteSpace(input))
			{
				return input.Split(new[] { Global.WebApiConstants.IdSeparator }, StringSplitOptions.RemoveEmptyEntries)
					.Where(t => int.TryParse(t, out var m))
					.Select(int.Parse);
			}

			return Enumerable.Empty<int>();
		}

		/// <summary>
		/// Convert string to URI
		/// </summary>
		/// <param name="s"></param>
		/// <returns></returns>
		public static Uri GetUri(this string s)
		{
			if (string.IsNullOrWhiteSpace(s))
				return null;
			try
			{
				return new UriBuilder(s).Uri;
			}
			catch
			{
				return null;
			}
		}
	}
}