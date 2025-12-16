using Musafir.Domain;
using System.Xml;

namespace Musafir.Data
{
	public sealed class XmlBookReader
	{
		public IEnumerable<(Book Book, InvalidBook Invalid)> Read(string filePath)
		{
			using var reader = XmlReader.Create(filePath, new XmlReaderSettings
			{
				IgnoreComments = true,
				IgnoreWhitespace = true
			});

			while (reader.Read())
			{
				if (reader.NodeType == XmlNodeType.Element && reader.Name == "book")
				{
					yield return ParseBook(reader);
				}
			}
		}

		private static (Book Book, InvalidBook Invalid) ParseBook(XmlReader reader)
		{
			string title = null, author = null, genre = null, yearText = null, publisher = null;

			while (reader.Read())
			{
				if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "book")
					break;

				if (reader.NodeType != XmlNodeType.Element)
					continue;

				reader.Read();

				switch (reader.Name)
				{
					case "title": title = reader.Value; break;
					case "author": author = reader.Value; break;
					case "genre": genre = reader.Value; break;
					case "year": yearText = reader.Value; break;
					case "publisher": publisher = reader.Value; break;
				}
			}

			if (!int.TryParse(yearText, out var year) || year <= 0)
			{
				return (null, new InvalidBook(title, "Invalid year"));
			}

			if (!Uri.TryCreate(publisher, UriKind.Absolute, out var uri) ||
				(uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
			{
				return (null, new InvalidBook(title, "Invalid publisher"));
			}

			return (
				new Book(title, author, genre, year, publisher),
				null
			);
		}
	}
}
