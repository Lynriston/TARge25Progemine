using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;

namespace TARge25Shop.Core.ServiceInterface
{
    public interface ILibraryServices
    {
        Task<Book> AddBook(LibraryDto.Book dto);
        Task<Book> UpdateBook(LibraryDto.Book dto);
        Task<Book> DetailAsync(Guid id);
        Task<Book> DeleteBook(Guid id);
        Task<Book> BookDetails(Guid id);
    }
}
