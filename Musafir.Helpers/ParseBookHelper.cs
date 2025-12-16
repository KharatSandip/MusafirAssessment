using Musafir.Domain;
using System;
using System.Xml;

namespace Musafir.Helpers
{
	public static class ParseBookHelper
	{
		// Optimized URL validation - avoids repeated string operations
		private static bool IsValidPublisherUrl(string publisher)
		{
			if (string.IsNullOrEmpty(publisher) || publisher.Length < 10)
				return false;

			// Fast prefix check using Span for zero allocations
			ReadOnlySpan<char> span = publisher.AsSpan();

			bool hasHttp = span.Length >= 7 &&
						  span.Slice(0, 7).Equals("http://", StringComparison.OrdinalIgnoreCase);
			bool hasHttps = span.Length >= 8 &&
						   span.Slice(0, 8).Equals("https://", StringComparison.OrdinalIgnoreCase);

			if (!hasHttp && !hasHttps)
				return false;

			// Only do full URI validation if prefix matches
			return Uri.TryCreate(publisher, UriKind.Absolute, out var uri) &&
				   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
		}

		public static (Book? Book, InvalidBook? Invalid) ParseBook(XmlReader reader)
		{
			// Use local variables instead of array - compiler optimizes this
			string title = null;
			string author = null;
			string genre = null;
			string yearText = null;
			string publisher = null;

			int initialDepth = reader.Depth;

			// Move into the <book> element
			if (!reader.Read())
				return (null, new InvalidBook(null, "Unable to read book element"));

			// Single pass through children with optimized switch
			while (reader.Depth > initialDepth)
			{
				if (reader.NodeType == XmlNodeType.Element)
				{
					// Pattern matching switch for better performance
					switch (reader.Name)
					{
						case "title":
							title = reader.ReadElementContentAsString();
							break;
						case "author":
							author = reader.ReadElementContentAsString();
							break;
						case "genre":
							genre = reader.ReadElementContentAsString();
							break;
						case "year":
							yearText = reader.ReadElementContentAsString();
							break;
						case "publisher":
							publisher = reader.ReadElementContentAsString();
							break;
						default:
							reader.Skip(); // Skip unknown elements efficiently
							break;
					}
				}
				else
				{
					reader.Read();
				}
			}

			// Fast year validation - check length first
			if (yearText == null || yearText.Length == 0 || yearText.Length > 4)
				return (null, new InvalidBook(title, "Invalid year"));

			// Manual parsing is faster than int.TryParse for short strings
			int year = 0;
			for (int i = 0; i < yearText.Length; i++)
			{
				char c = yearText[i];
				if (c < '0' || c > '9')
					return (null, new InvalidBook(title, "Invalid year"));
				year = year * 10 + (c - '0');
			}

			if (year <= 0)
				return (null, new InvalidBook(title, "Invalid year"));

			// Fast publisher validation
			if (!IsValidPublisherUrl(publisher))
				return (null, new InvalidBook(title, "Invalid publisher"));

			return (new Book(title, author, genre, year, publisher), null);
		}
	}
}