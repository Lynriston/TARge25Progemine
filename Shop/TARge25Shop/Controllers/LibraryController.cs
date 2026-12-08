using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;
using TARge25Shop.Models.Library;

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
                .Select(x => new Models.Library.Book
                {
                    Id = x.Id,
                    Title = x.Title,
                    Author = x.Author,
                    PublishingYear = x.PublishingYear,
                    IsAvaliable = x.IsAvaliable,
                });

            return View(result);
        }
    }
}
