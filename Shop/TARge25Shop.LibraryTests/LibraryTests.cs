using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;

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
                Title = "Andmebaaside alused"
            };
            var result = await Svc<ILibraryServices>().GetBooksAsync(searchData);

            Assert.Equal(result[0].Title, "Andmebaaside alused");
            Assert.NotEqual(result[0].Title, "„Tarkvara testimine");
            Assert.NotEqual(result[0].Title, "„Veebirakendused");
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
    }
}
