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
    }
}
