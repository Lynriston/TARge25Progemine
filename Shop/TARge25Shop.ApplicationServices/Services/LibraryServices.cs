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
            book.IsAvaliable = (bool)dto.IsAvaliable;

            _context.Book.Add(book);
            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book> UpdateBook(LibraryDto.Book dto)
        {
            Book book = new();

            book.Id = dto.Id;
            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishingYear = dto.PublishingYear;
            book.IsAvaliable = (bool)dto.IsAvaliable;

            _context.Book.Update(book);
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
                .FirstOrDefaultAsync(x => x.Id == id);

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
            Loan loan = new();

            loan.Id = Guid.NewGuid();
            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = dto.LoanDate;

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
                query = query.Where(book => book.PublishingYear == dto.PublishingYear);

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


    }
}
