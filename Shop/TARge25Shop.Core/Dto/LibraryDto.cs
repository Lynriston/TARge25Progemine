using System;
using System.Collections.Generic;
using System.Text;

namespace TARge25Shop.Core.Dto
{
    public class LibraryDto
    {
        public class Book
        {
            public Guid Id { get; set; }
            public string Title { get; set; } 
            public string Author { get; set; }
            public int PublishingYear { get; set; }
            public bool? IsAvaliable { get; set; }
            public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        }

        public class Loan
        {
            public Guid Id { get; set; }
            public Guid BookId { get; set; }
            public Guid ReaderId { get; set; }
            public DateTime LoanDate { get; set; }
            public DateTime? ReturnDate { get; set; }

            public Book Book { get; set; }

            public string BookTitle { get; set; }
            public Reader Reader { get; set; }
            public string ReaderName { get; set; }

        }

        public class Reader
        {
            public Guid Id { get; set; }
            public string FullName { get; set; }
            public string Email { get; set; }
            public ICollection<Loan> Loans { get; set; } = new List<Loan>();
        }
    }
}
