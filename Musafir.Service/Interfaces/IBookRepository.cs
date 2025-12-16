using Musafir.Domain;
using Musafir.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musafir.Service.Interfaces
{
	public interface IBookRepository
	{
		public (List<BookModel> Valid, List<InvalidBookModel> Invalid) GetBooks();
	}
}
