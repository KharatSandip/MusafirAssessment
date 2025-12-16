using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Musafir.Models;
using Musafir.Service.Interfaces;
using System.Text.Json;

namespace Musafir.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class BooksController : ControllerBase
	{
		private readonly IBookService _service;

		public BooksController(IBookService service)
		{
			_service = service;
		}

		[HttpGet("valid")]
		public IActionResult GetBooks()
		{
			var result = _service.GetBooks();

			return Ok(new
			{
				validBooks = result.Valid,
				invalidBooks = result.Invalid
			});
		}



	}
}
