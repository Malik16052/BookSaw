using Liquorstore2.Models;
using Microsoft.EntityFrameworkCore;

namespace Liquorstore2.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }
        
        public DbSet<Bottle> Bottles { get; set; }
        public DbSet<Image> Images { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Description> Descriptions { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }


    }
}
