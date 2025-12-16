using Musafir.Domain;
using Musafir.Models;
using Musafir.Service.Interfaces;

namespace Musafir.Service
{
	public sealed class BookService : IBookService
	{
		private readonly IBookRepository _repo;

		public BookService(IBookRepository repo)
		{
			_repo = repo;
		}

		public (List<BookModel> Valid, List<InvalidBookModel> Invalid) GetBooks()
		{
			return _repo.GetBooks();
		}
	}
}
