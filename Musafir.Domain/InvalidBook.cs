using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Musafir.Domain
{
	public sealed class InvalidBook
	{
		public string Title { get; }
		public string Reason { get; }

		public InvalidBook(string title, string reason)
		{
			Title = title;
			Reason = reason;
		}
	}
}
