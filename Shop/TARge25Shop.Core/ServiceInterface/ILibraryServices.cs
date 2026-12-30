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
        Task<Loan> LoanAsync(Guid id);
        Task<Book> DeleteBook(Guid id);
        Task<Book> BookDetails(Guid id);
        Task<Reader> AddReader(LibraryDto.Reader dto);
        Task<Loan> AddLoan(LibraryDto.Loan dto);
        Task<List<LibraryDto.Book>> GetBooksAsync(LibraryDto.Book dto);
        Task<List<LibraryDto.Reader>> SearchReaderAsync(string query);
        Task<List<LibraryDto.Book>> SearchBookAsync(string query);
        Task<List<LibraryDto.Loan>> GetLoanAsync(string title, Guid? id, bool? isReturned);
        Task<Loan> ReturnLoanAsync(LibraryDto.Loan dto);
    }
}
