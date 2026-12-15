using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using TARge25Shop.Models.Library;
using TARge25Shop.Models.Spaceship;
using static System.Net.Mime.MediaTypeNames;
using static TARge25Shop.Core.Dto.LibraryDto;
using static TARge25Shop.Models.Library.LibraryIndexViewModel;

namespace TARge25Shop.Controllers
{
    public class LibraryController : Controller
    {
        private readonly ILibraryServices _libraryServices;
        private readonly TARge25ShopContext _context;

        public LibraryController
            (
            ILibraryServices libraryServices,
            TARge25ShopContext context
            )
        {
            _libraryServices = libraryServices;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var result = _context.Book
                .Select(x => new BookViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Author = x.Author,
                    PublishingYear = x.PublishingYear,
                    IsAvaliable = x.IsAvaliable,
                });

            return View(result);
        }

        [HttpGet]
        public IActionResult AddBook()
        {
            AddUpdateBookViewModel result = new();

            return View("AddUpdate", result);
        }
        [HttpPost]
        public async Task<IActionResult> AddBook(AddUpdateBookViewModel vm)
        {
            var dto = new LibraryDto.Book
            {
                Id = vm.Id,
                Title = vm.Title,
                Author = vm.Author,
                PublishingYear = vm.PublishingYear,
                IsAvaliable = vm.IsAvaliable,
            };

            var result = await _libraryServices.AddBook(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetBookBy(LibraryDto.Book dto)
        {
            var books = await _libraryServices.GetBooksAsync(dto);

            var vm = books.Select(book => new LibraryIndexViewModel.Book
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishingYear = book.PublishingYear,
                IsAvaliable = (bool)book.IsAvaliable,
            });

            return View("Index", vm);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateBook(Guid id)
        {
            var book = await _libraryServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            var vm = new AddUpdateBookViewModel();

            vm.Id = book.Id;
            vm.Title = book.Title;
            vm.Author = book.Author;
            vm.PublishingYear = book.PublishingYear;
            vm.IsAvaliable = book.IsAvaliable;

            return View("AddUpdate", vm);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateBook(AddUpdateBookViewModel vm)
        {
            var dto = new LibraryDto.Book()
            {
                Id = vm.Id,
                Title = vm.Title,
                Author = vm.Author,
                PublishingYear = vm.PublishingYear,
                IsAvaliable = vm.IsAvaliable,
            };

            var result = await _libraryServices.UpdateBook(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var book = await _libraryServices.DetailAsync(id);

            if (book == null)
            {
                return NotFound();
            }

            var vm = new DeleteBookViewModel();

            vm.Id = book.Id;
            vm.Author = book.Author;
            vm.PublishingYear = book.PublishingYear;
            vm.IsAvaliable = book.IsAvaliable;

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmation(Guid id)
        {
            var book = await _libraryServices.DeleteBook(id);

            if (book == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        //Teha Detaili vaate meetod
        public async Task<IActionResult> BookDetails(Guid id)
        {
            var book = await _libraryServices.BookDetails(id);
            if (book == null)
            {
                return NotFound();
            }

            var vm = new BookDetailViewModel();

            vm.Id = book.Id;
            vm.Title = book.Title;
            vm.Author = book.Author;
            vm.PublishingYear = book.PublishingYear;
            vm.IsAvaliable = book.IsAvaliable;
            vm.Loans = book.Loans;

            return View(vm);
        }

        [HttpGet]
        public IActionResult AddReader()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddReader(AddReaderViewModel vm)
        {
            var dto = new LibraryDto.Reader
            {
                FullName = vm.FullName,
                Email = vm.Email
            };

            var result = await _libraryServices.AddReader(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> SearchReader(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Json(new List<object>());

            var readers = await _libraryServices.SearchReaderAsync(query);

            var result = readers.Select(reader => new
            {
                id = reader.Id,
                fullName = reader.FullName,
                email = reader.Email
            });

            return Json(result);
        }
        [HttpGet]
        public async Task<IActionResult> SearchBooks(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return Json(new List<object>());

            var book = await _libraryServices.SearchBookAsync(query);

            var result = book.Select(book => new
            {
                id = book.Id,
                title = book.Title,
                year = book.PublishingYear,
                author = book.Author
            });

            return Json(result);
        }

        [HttpGet]
        public IActionResult AddLoan()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateLoan(AddLoanViewModel vm)
        {
            var dto = new LibraryDto.Loan
            {
                Id = Guid.NewGuid(),
                BookId = vm.BookId,
                ReaderId = vm.ReaderId,
                LoanDate = DateTime.Now,
            };

            var result = await _libraryServices.AddLoan(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Loans(string title, Guid? id, bool? isReturned)
        {
            var loans = await _libraryServices.GetLoanAsync(title, id, isReturned);

            var result = loans.Select(loan => new AddLoanViewModel
            {
                Id = loan.Id,
                BookId = loan.BookId,
                ReaderId = loan.ReaderId,
                LoanDate = loan.LoanDate,
                ReturnDate = loan.ReturnDate
            }).ToList();

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> ReturnLoan(Guid id)
        {
            var loan = await _libraryServices.LoanAsync(id);

            if (loan == null)
            {
                return NotFound();
            }

            var vm = new UpdateLoanViewModel();

            vm.Id = loan.Id;
            vm.BookId = loan.BookId;
            vm.ReaderId = loan.ReaderId;
            vm.LoanDate = loan.LoanDate;
            vm.ReturnDate = loan.ReturnDate;

            return View(vm);


        }

        [HttpPost]
        public async Task<IActionResult>ReturnLoan(UpdateLoanViewModel vm)
        {
            var dto = new LibraryDto.Loan
            {
                Id = vm.Id,
                BookId = vm.BookId,
                ReaderId = vm.ReaderId,
                LoanDate = vm.LoanDate,
                ReturnDate = DateTime.Now
            };

            var result = await _libraryServices.ReturnLoanAsync(dto);

            if (result == null)
            {
                return View(vm);
            }

            return RedirectToAction("Loans");
        }
    }
}
