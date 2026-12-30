using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using TARge25Shop.Data.Migrations;

namespace TARge25Shop.ApplicationServices.Services
{
    public class LibraryServices : ILibraryServices
    {
        private readonly TARge25ShopContext _context;

        public LibraryServices
            (
            TARge25ShopContext context
            )
        {
            _context = context;
        }

        public async Task<Book> AddBook(LibraryDto.Book dto)
        {
            Book book = new();

            book.Id = Guid.NewGuid();
            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishingYear = dto.PublishingYear;
            book.IsAvaliable = dto.IsAvaliable ?? true;

            _context.Book.Add(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book> UpdateBook(LibraryDto.Book dto)
        {
            Book book = await _context.Book.FirstOrDefaultAsync(b => b.Id == dto.Id);
            if (book == null)
                return null;

            book.Id = dto.Id;
            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishingYear = dto.PublishingYear;
            book.IsAvaliable = (bool)dto.IsAvaliable;

            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book> DetailAsync(Guid id)
        {
            var book = await _context.Book
                .FirstOrDefaultAsync(x => x.Id == id);

            return book;
        }

        public async Task<Book> DeleteBook(Guid id)
        {
            var result = await _context.Book
                .Include(x => x.Loans)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result == null)
                return null;

            var hasActiveLoan = result.Loans.Any(l => l.ReturnDate == null);
            if (hasActiveLoan)
                return null;

            _context.Book.Remove(result);
            await _context.SaveChangesAsync();

            return result;
        }

        public async Task<Book> BookDetails(Guid id)
        {
            var result = await _context.Book
                .FirstOrDefaultAsync(x => x.Id == id);

            return result;
        }

        public async Task<Reader> AddReader(LibraryDto.Reader dto)
        {
            Reader reader = new();

            reader.Id = Guid.NewGuid();
            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            _context.Reader.Add(reader);
            await _context.SaveChangesAsync();

            return reader;
        }

        public async Task<Loan> AddLoan(LibraryDto.Loan dto)
        {
            var book = await _context.Book.FindAsync(dto.BookId);
            if (book == null)
                return null;

            book.IsAvaliable = false;

            Loan loan = new();

            loan.Id = Guid.NewGuid();
            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = dto.LoanDate;
            loan.Book = book;

            _context.Loan.Add(loan);
            await _context.SaveChangesAsync();

            return loan;
        }

        public async Task<List<LibraryDto.Book>> GetBooksAsync(LibraryDto.Book dto)
        {
            IQueryable<Book> query = _context.Book;

            if (!string.IsNullOrEmpty(dto.Title))
                query = query.Where(book => book.Title.Contains(dto.Title));
            if (!string.IsNullOrEmpty(dto.Author))
                query = query.Where(book => book.Author.Contains(dto.Author));

            if (dto.PublishingYear > 0)
                query = query.Where(book => book.PublishingYear == dto.PublishingYear);

            if (dto.IsAvaliable.HasValue)
                query = query.Where(book => book.IsAvaliable == dto.IsAvaliable);

            var result = await query.Select(book => new LibraryDto.Book
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishingYear = book.PublishingYear,
                IsAvaliable = book.IsAvaliable
            }).ToListAsync();

            return result;
        }

        public async Task<List<LibraryDto.Reader>> SearchReaderAsync(string query)
        {
            var readers = await _context.Reader
                .Where(readers => readers.FullName.Contains(query))
                .Take(10)
                .Select(readers => new LibraryDto.Reader
                {
                    Id = readers.Id,
                    FullName = readers.FullName,
                    Email = readers.Email
                }).ToListAsync();

            return readers;
        }

        public async Task<List<LibraryDto.Book>> SearchBookAsync(string query)
        {
            var books = await _context.Book
                .Where(book => book.Title.Contains(query) || book.Author.Contains(query))
                .Where(book => book.IsAvaliable.Equals(true))
                .Take(10)
                .Select(book => new LibraryDto.Book
                {
                    Id = book.Id,
                    Title = book.Title,
                    PublishingYear = book.PublishingYear,
                    Author = book.Author
                }).ToListAsync();

            return books;
        }

        public async Task<Loan> LoanAsync(Guid id)
        {
            var loan = await _context.Loan
                .Include(loan => loan.Book)
                .Include(loan => loan.Reader)
                .FirstOrDefaultAsync(x => x.Id == id);

            return loan;
        }

        public async Task<List<LibraryDto.Loan>> GetLoanAsync(string title, Guid? id, bool? isReturned)
        {
            var query = _context.Loan
                .OrderByDescending(book => book.LoanDate)
                .Include(loan => loan.Book)
                .Include(loan => loan.Reader)
                .AsQueryable();

            if (isReturned.HasValue)
            {
                if (isReturned.Value == true)
                    query = query.Where(loan => loan.ReturnDate != null);
                else
                    query = query.Where(loan => loan.ReturnDate == null);
            }

            if (id.HasValue && id.Value != Guid.Empty)
                query = query.Where(loan => loan.ReaderId == id.Value);

            if (!string.IsNullOrWhiteSpace(title))
                query = query.Where(loan => loan.Book.Title.Contains(title));

            var result = await query
                .Select(loan => new LibraryDto.Loan
                {
                    Id = loan.Id,
                    BookId = loan.BookId,
                    ReaderId = loan.ReaderId,
                    LoanDate = loan.LoanDate,
                    ReturnDate = loan.ReturnDate,

                    BookTitle = loan.Book.Title,
                    ReaderName = loan.Reader.FullName
                }).ToListAsync();

            return result;
        }

        public async Task<Loan> ReturnLoanAsync(LibraryDto.Loan dto)
        {
            var loan = await LoanAsync(dto.Id);

            if (loan == null)
                return null;

            loan.ReturnDate = dto.ReturnDate ?? DateTime.Now;

            if (loan.Book != null)
                loan.Book.IsAvaliable = true;

            await _context.SaveChangesAsync();

            return loan;
        }
    }
}
