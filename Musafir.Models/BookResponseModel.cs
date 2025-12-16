using Musafir.Domain;

namespace Musafir.Models
{
	public sealed class BookResponseModel
	{
		//public List<BookModel> ValidBooks { get; set; } = new();
		//public List<InvalidBookModel> InvalidBooks { get; set; } = new();

		public Book? Book { get; init; }
		public InvalidBook? Invalid { get; init; }
	}

	public sealed class BookModel
	{
		public string Title { get; set; }
		public string Author { get; set; }
		public string Genre { get; set; }
		public int Year { get; set; }
		public string Publisher { get; set; }
	}

	public sealed class InvalidBookModel
	{
		public string Title { get; set; }
		public string Reason { get; set; }
	}
}
