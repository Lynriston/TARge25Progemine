using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace TARge25Shop.ApplicationServices.Services
{
    public class LibraryServices : ILibraryServices
    {
        private readonly ILibraryServices _libraryServices;
        private readonly TARge25ShopContext _context;

        public LibraryServices
            (
            ILibraryServices libraryServices,
            TARge25ShopContext context
            )
        {
            _libraryServices = libraryServices;
            _context = context;
        }
    }
}
