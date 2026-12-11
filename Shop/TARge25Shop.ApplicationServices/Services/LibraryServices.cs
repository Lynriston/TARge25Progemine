using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace TARge25Shop.ApplicationServices.Services
{
    public class LibraryServices : ILibraryServices
    {
        private readonly TARge25ShopContext _context;

        public LibraryServices
            (
            TARge25ShopContext context
            )
        {
            _context = context;
        }
    }
}
