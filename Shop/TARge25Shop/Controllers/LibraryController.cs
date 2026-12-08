using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.Domain;
using TARge25Shop.Core.Dto;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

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

        public IActionResult Index()
        {
            return View();
        }
    }
}
