using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace TARge25Shop.LibraryTests
{
    public class LibraryTests : TestBase
    {
        //Testid
        //X1
        [Fact]
        public async Task Should_GetIsAvailableTrue_WhenBookIsCreated()
        {
            //Arrange
            LibraryDto.Book dto = new()
            {
                Title = "Harry Potter and the Philosopher's Stone",
                Author = "J.K. Rowling",
                PublishingYear = 1997
            };

            //Act
            var createdBook = await Svc<ILibraryServices>().AddBook(dto);

            // Assert
            Assert.NotNull(createdBook);
            Assert.Equal(createdBook.Title, dto.Title);
            Assert.True(createdBook.IsAvaliable);
        }

        //X2
        [Fact]
        public async Task Should_GetBooksByPublishingYear_WhenGetByPublishingYear()
        {
            LibraryDto.Book dtoA = MockBookDataA();
            LibraryDto.Book dtoB = MockBookDataB();
            LibraryDto.Book dtoC = MockBookDataC();

            var bookA = await Svc<ILibraryServices>().AddBook(dtoA);
            var bookB = await Svc<ILibraryServices>().AddBook(dtoB);
            var bookC = await Svc<ILibraryServices>().AddBook(dtoC);

            LibraryDto.Book searchData = new()
            {
                PublishingYear = 2020
            };
            var result = await Svc<ILibraryServices>().GetBooksAsync(searchData);

            Assert.Equal(result[0].PublishingYear, 2020);
            Assert.NotEqual(result[0].PublishingYear, 2010);
            Assert.Equal(result[1].PublishingYear, 2020);
        }
        [Fact]
        //X3 
        public async Task Should_GetBookByTitle_WhenGetByTitle()
        {
            LibraryDto.Book dtoA = MockBookDataA();
            LibraryDto.Book dtoB = MockBookDataB();
            LibraryDto.Book dtoC = MockBookDataC();

            var bookA = await Svc<ILibraryServices>().AddBook(dtoA);
            var bookB = await Svc<ILibraryServices>().AddBook(dtoB);
            var bookC = await Svc<ILibraryServices>().AddBook(dtoC);

            LibraryDto.Book searchData = new()
            {
                Title = "Andmebaasi alused"
            };
            var result = await Svc<ILibraryServices>().GetBooksAsync(searchData);

            Assert.Equal(result[0].Title, "Andmebaasi alused");
            Assert.NotEqual(result[0].Title, "Tarkvara testimine");
            Assert.NotEqual(result[0].Title, "Veebirakendused");
        }

        //X4
        [Fact]
        public async Task Should_ReturnLoanById_WhenReturnDateIsNull()
        {
            LibraryDto.Book bookB = MockActiveBookB();
            LibraryDto.Reader readerA = MockActiveReaderA();
            LibraryDto.Loan loan = MockActiveLoanWithNullReturnDate();

            var activeBook = await Svc<ILibraryServices>().AddBook(bookB);
            var activeReader = await Svc<ILibraryServices>().AddReader(readerA);

            loan.BookId = activeBook.Id;
            loan.ReaderId = activeReader.Id;

            var activeLoan = await Svc<ILibraryServices>().AddLoan(loan);

            LibraryDto.Loan returnLoan = new()
            {
                Id = activeLoan.Id,
                BookId = activeLoan.BookId,
                ReaderId = activeLoan.ReaderId,
                ReturnDate = null
            };

            var result = await Svc<ILibraryServices>().ReturnLoanAsync(returnLoan);

            Assert.NotNull(result);
            Assert.NotNull(result.ReturnDate);
            Assert.Equal(activeLoan.Id, result.Id);
            Assert.Equal(activeLoan.BookId, result.BookId);
            Assert.Equal(activeLoan.ReaderId, result.ReaderId);
        }

        //X5
        [Fact]
        public async Task Should_GetNewBookTitle_WhenTitleIsUpdated()
        {
            //Arrange
            LibraryDto.Book dto = MockBookDataA();
            var originalTitle = dto.Title;

            var bookA = await Svc<ILibraryServices>().AddBook(dto);

            //Act
            LibraryDto.Book newDto = new()
            {
                Id = bookA.Id,
                Title = "Harry Potter & The Goblet of Fire",
                Author = "J. K. Rowling",
                PublishingYear = bookA.PublishingYear,
                IsAvaliable = bookA.IsAvaliable,

            };

            await Svc<ILibraryServices>().UpdateBook(newDto);

            var result = await Svc<ILibraryServices>().BookDetails(bookA.Id);
            //Assert

            Assert.Equal(bookA.Id, result.Id);
            Assert.Equal(newDto.Title, result.Title);
            Assert.NotEqual(originalTitle, result.Title);
        }

        //X6
        [Fact]
        public async Task Should_ReturnIsAvailibleTrue_WhenReturnDateIsSet()
        {
            //Arrange

            LibraryDto.Book dto = MockBookDataB();
            var book = await Svc<ILibraryServices>().AddBook(dto);

            LibraryDto.Reader readerDto = MockActiveReaderA();
            var reader = await Svc<ILibraryServices>().AddReader(readerDto);

            LibraryDto.Loan loanDto = new LibraryDto.Loan
            {
                ReaderId = reader.Id,
                BookId = book.Id,
                LoanDate = DateTime.Now,
            };
            var loanB = await Svc<ILibraryServices>().AddLoan(loanDto);
            Assert.NotNull(loanB);
            Assert.False(loanB.Book.IsAvaliable);
            Assert.Null(loanB.ReturnDate);
            //Act

            LibraryDto.Loan returnLoanDto = new LibraryDto.Loan
            {
                Id = loanB.Id,
                ReaderId = loanB.ReaderId,
                BookId = loanB.BookId,
                LoanDate = loanB.LoanDate
            };

            await Svc<ILibraryServices>().ReturnLoanAsync(returnLoanDto);

            var result = await Svc<ILibraryServices>().LoanAsync(loanB.Id);
            //Assert

            Assert.NotNull(result);
            //Assert.NotNull(loanB);
            //Assert.Null(loanB.ReturnDate);
            Assert.NotNull(result.ReturnDate);
            //Assert.False(loanB.Book.IsAvaliable);
            Assert.True(result.Book.IsAvaliable);
        }

        //X7
        [Fact]
        public async Task Should_FindReader_WhenReaderIsAdded()
        {
            //Arrange

            LibraryDto.Reader readerDto = MockReaderA();
            var reader = await Svc<ILibraryServices>().AddReader(readerDto);

            //Act

            string readerList = "Kati Kask";

            var searchReader = await Svc<ILibraryServices>().SearchReaderAsync(readerList);

            //Assert
            Assert.Equal(searchReader[0].FullName, readerDto.FullName);
        }

        //X8.1
        [Fact]
        public async Task ShouldNot_DeleteBook_WhenLoanIsActive()
        {
            //Arrange
            LibraryDto.Book bookDto = MockActiveBookB();
            var book = await Svc<ILibraryServices>().AddBook(bookDto);

            LibraryDto.Reader readerDto = MockActiveReaderA();
            var reader = await Svc<ILibraryServices>().AddReader(readerDto);

            var loanDto = new LibraryDto.Loan
            {
                ReaderId = reader.Id,
                BookId = book.Id,
                LoanDate = DateTime.Now,
            };
            await Svc<ILibraryServices>().AddLoan(loanDto);

            //Act
            var result = await Svc<ILibraryServices>().DeleteBook(book.Id);

            var bookAsync = await Svc<ILibraryServices>().BookDetails(book.Id);

            //Assert
            Assert.Null(result);
            Assert.NotNull(bookAsync);
        }

        //X8.2
        [Fact]
        public async Task Should_DeleteBook_WhenNoLoansActive()
        {
            //Arrange
            LibraryDto.Book bookDto = MockActiveBookB();
            var book = await Svc<ILibraryServices>().AddBook(bookDto);

            //Act
            var result = await Svc<ILibraryServices>().DeleteBook(book.Id);

            var bookAsync = await Svc<ILibraryServices>().BookDetails(book.Id);

            //Assert
            Assert.NotNull(result);
            Assert.Null(bookAsync);
        }

        //X9
        [Fact]
        public async Task Should_ReturnOnlyTheLoansOfASingleReader_WhenMakingQuery1()
        {
            //Arrange
            LibraryDto.Book bookDtoA = MockBookDataA();
            LibraryDto.Book bookDtoB = MockBookDataB();
            LibraryDto.Book activeBookDto = MockActiveBookB();

            var bookA = await Svc<ILibraryServices>().AddBook(bookDtoA);
            var bookB = await Svc<ILibraryServices>().AddBook(bookDtoB);
            var activeBook = await Svc<ILibraryServices>().AddBook(activeBookDto);

            LibraryDto.Reader readerDto1 = MockActiveReaderA();
            LibraryDto.Reader readerDto2 = MockReaderA();

            var reader1 = await Svc<ILibraryServices>().AddReader(readerDto1);
            var reader2 = await Svc<ILibraryServices>().AddReader(readerDto2);

            var activeLoanDto = new LibraryDto.Loan
            {
                ReaderId = reader1.Id,
                BookId = activeBook.Id,
                BookTitle = activeBook.Title,
            };
            var activeLoanReader1 = await Svc<ILibraryServices>().AddLoan(activeLoanDto);

            var returnedLoanDto = new LibraryDto.Loan
            {
                ReaderId = reader1.Id,
                BookId = bookA.Id,
                BookTitle = bookA.Title,
            };
            var returnedLoanReader1 = await Svc<ILibraryServices>().AddLoan(returnedLoanDto);

            var loanDtoReader2 = new LibraryDto.Loan
            {
                ReaderId = reader2.Id,
                BookId = bookB.Id,
                BookTitle = bookB.Title,
            };
            var LoanReader2 = await Svc<ILibraryServices>().AddLoan(loanDtoReader2);

            var returnReturnedDto = new LibraryDto.Loan
            {
                Id = returnedLoanReader1.Id,
                ReaderId = returnedLoanReader1.ReaderId,
                BookId = returnedLoanReader1.BookId,
                LoanDate = returnedLoanReader1.LoanDate,
            };
            await Svc<ILibraryServices>().ReturnLoanAsync(returnReturnedDto);

            //Act
            string title = "";
            Guid readerId = reader1.Id;
            bool? isReturned = false;

            var result = await Svc<ILibraryServices>().GetLoanAsync(title, readerId, isReturned);

            isReturned = true;
            var result2 = await Svc<ILibraryServices>().GetLoanAsync(title, readerId, isReturned);

            isReturned = null;
            var result3 = await Svc<ILibraryServices>().GetLoanAsync(title, readerId, isReturned);

            //Assert
            Assert.Single(result);
            Assert.All(result, loan =>
            {
                Assert.Equal(reader1.Id, loan.ReaderId);
                Assert.Equal(activeLoanReader1.Id, loan.Id);
                Assert.Null(loan.ReturnDate);
            });

            Assert.Single(result2);
            Assert.All(result2, loan =>
            {
                Assert.Equal(reader1.Id, loan.ReaderId);
                Assert.Equal(returnedLoanReader1.Id, loan.Id);
                Assert.NotNull(loan.ReturnDate);
            });

            Assert.Equal(2, result3.Count);
            Assert.All(result3, loan => Assert.Equal(reader1.Id, loan.ReaderId));
            Assert.Contains(result3, loan => loan.ReturnDate is null && loan.Id == activeLoanReader1.Id);
            Assert.Contains(result3, loan => loan.ReturnDate is not null && loan.Id == returnedLoanReader1.Id);
        }

        //X10
        [Fact]
        public async Task Should_GetBookByAuthor_WhenGivenCorrectData()
        {
            //Arrange
            LibraryDto.Book bookDtoA = MockBookDataA();
            var bookA = await Svc<ILibraryServices>().AddBook(bookDtoA);

            LibraryDto.Book bookDtoB = MockBookDataB();
            var bookB = await Svc<ILibraryServices>().AddBook(bookDtoB);

            //Act
            LibraryDto.Book searchBook = new()
            {
                Author = "Mari Tamm"
            };

            var result = await Svc<ILibraryServices>().GetBooksAsync(searchBook);
            //Asseret

            Assert.NotEmpty(result);
            Assert.Equal(result[0].Author, bookDtoA.Author);
            Assert.NotEqual(result[0].Author, bookDtoB.Author);
            Assert.Throws<ArgumentOutOfRangeException>(() => result[1]);
        }

        //Testandmed
        private LibraryDto.Book MockBookDataA()
        {
            return new LibraryDto.Book
            {
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishingYear = 2020
            };
        }
        private LibraryDto.Book MockBookDataB()
        {
            return new LibraryDto.Book
            {
                Title = "Andmebaasi alused",
                Author = "Jaan Kask",
                PublishingYear = 2010
            };
        }
        private LibraryDto.Book MockBookDataC()
        {
            return new LibraryDto.Book
            {
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishingYear = 2020
            };
        }

        private LibraryDto.Reader MockReaderA()
        {
            return new LibraryDto.Reader
            {
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };
        }

        private LibraryDto.Reader MockActiveReaderA()
        {
            return new LibraryDto.Reader
            {
                Id = Guid.Parse("bcd6cf4d-33aa-47f9-9ecf-c0977ea4036a"),
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };
        }

        private LibraryDto.Book MockActiveBookB()
        {
            return new LibraryDto.Book
            {
                Id = Guid.Parse("bcd6cf4d-33aa-47f9-9ecf-c0977ea4036f"),
                Title = "Andmebaasi alused",
                Author = "Jaan Kask",
                PublishingYear = 2010
            };
        }

        private LibraryDto.Loan MockActiveLoanWithNullReturnDate()
        {
            return new LibraryDto.Loan
            {
                BookId = Guid.Parse("bcd6cf4d-33aa-47f9-9ecf-c0977ea4036f"),
                ReaderId = Guid.Parse("eeddb4ed-608d-45ee-aaaa-a0ff8385e187"),
                ReturnDate = null

            };
        }
    }
}
