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
            book.IsAvaliable = dto.IsAvaliable;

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
            book.IsAvaliable = dto.IsAvaliable;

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
    }
}
