namespace Musafir.Domain
{
	public sealed class Book
	{
		public string Title { get; }
		public string Author { get; }
		public string Genre { get; }
		public int Year { get; }
		public string Publisher { get; }

		public Book(string title, string author, string genre, int year, string publisher)
		{
			Title = title;
			Author = author;
			Genre = genre;
			Year = year;
			Publisher = publisher;
		}
	}
}
