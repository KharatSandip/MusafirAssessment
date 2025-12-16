using Musafir.Domain;
using System.Xml;

namespace Musafir.Helpers
{
	public static class BookValidator
	{
		public static bool IsValidYear(string yearText, out int year)
		{
			return int.TryParse(yearText, out year) && year > 0;
		}

		public static bool IsValidPublisher(string publisher)
		{
			return Uri.TryCreate(publisher, UriKind.Absolute, out var uri)
				   && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
		}
	}
}
