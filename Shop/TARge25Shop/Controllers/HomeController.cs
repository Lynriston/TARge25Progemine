using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TARge25Shop.Models;

namespace TARge25Shop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Chat()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? code = null)
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                Code = code
            });
        }

        public IActionResult StatusCode(int code)
        {
            //ErrorViewModel vm = new();

            var vm = new ErrorViewModel
            {
                Code = code
            };
            Response.StatusCode = code;
            return View("~/Views/Shared/Error.cshtml", vm);
        }
    }
}
