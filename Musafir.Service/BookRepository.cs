using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using Musafir.Helpers;
using Musafir.Models;
using Musafir.Service.Interfaces;

namespace Musafir.Service
{
	public class BookRepository : IBookRepository
	{
		private readonly string _filePath;
		private const int ChunkSize = 5000; // Process 5000 books per chunk

		public BookRepository(string filePath)
		{
			_filePath = filePath;
		}

		public (List<BookModel> Valid, List<InvalidBookModel> Invalid) GetBooks()
		{
			// Step 1: Read all book XML strings into memory (fast sequential read)
			var bookXmlChunks = ReadBooksInChunks();

			// Step 2: Process chunks in parallel
			var validBag = new ConcurrentBag<BookModel>();
			var invalidBag = new ConcurrentBag<InvalidBookModel>();

			Parallel.ForEach(bookXmlChunks, new ParallelOptions
			{
				MaxDegreeOfParallelism = Environment.ProcessorCount
			},
			chunk =>
			{
				foreach (var bookXml in chunk)
				{
					using var stringReader = new StringReader(bookXml);
					using var xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
					{
						IgnoreWhitespace = true,
						IgnoreComments = true,
						ConformanceLevel = ConformanceLevel.Fragment
					});

					xmlReader.Read(); // Move to <book>
					var (book, invalidBook) = ParseBookHelper.ParseBook(xmlReader);

					if (book != null)
					{
						validBag.Add(new BookModel
						{
							Title = book.Title,
							Author = book.Author,
							Genre = book.Genre,
							Year = book.Year,
							Publisher = book.Publisher
						});
					}
					else if (invalidBook != null)
					{
						invalidBag.Add(new InvalidBookModel
						{
							Title = invalidBook.Title,
							Reason = invalidBook.Reason
						});
					}
				}
			});

			return (validBag.ToList(), invalidBag.ToList());
		}

		private List<List<string>> ReadBooksInChunks()
		{
			var chunks = new List<List<string>>();
			var currentChunk = new List<string>(ChunkSize);

			using var fileStream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536);
			using var reader = XmlReader.Create(fileStream, new XmlReaderSettings
			{
				IgnoreWhitespace = true,
				IgnoreComments = true
			});

			while (reader.ReadToFollowing("book"))
			{
				// Read the entire <book> element as string
				string bookXml = reader.ReadOuterXml();
				currentChunk.Add(bookXml);

				if (currentChunk.Count >= ChunkSize)
				{
					chunks.Add(currentChunk);
					currentChunk = new List<string>(ChunkSize);
				}
			}

			if (currentChunk.Count > 0)
				chunks.Add(currentChunk);

			return chunks;
		}
	}
}

// Usage in Program.cs or Startup:
// services.AddScoped<IBookRepository>(sp => 
//     new ParallelBookRepository("path/to/books.xml"));