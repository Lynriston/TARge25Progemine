using Microsoft.EntityFrameworkCore;
using TARge25Shop.Core.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace TARge25Shop.Data
{
    //nimetasime classi TARge25ShopContext, mis pärib DbContext klassi.
    public class TARge25ShopContext : IdentityDbContext<ApplicationUser>
    {
        // Tegime konteksti, mis p'rib DbContext klassi.
        public TARge25ShopContext(DbContextOptions<TARge25ShopContext> options) : base(options) { }


        //Lisada DbSet, mis seotub meie domain klassiga Spaceship.
        public DbSet<Spaceship> Spaceships { get; set; }
        public DbSet<FileToApi> FileToApis { get; set; }
        public DbSet<RealEstate> RealEstate { get; set; }
        public DbSet<FileToDatabase> FileToDatabases { get; set; }
        //public DbSet<IdentityUser> ApplicationUsers { get; set; }

        //Seon Domain klassiga Library
        public DbSet<Library> Library { get; set; }

    }
}