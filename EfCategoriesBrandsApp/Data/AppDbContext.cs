using Microsoft.EntityFrameworkCore;
using EfCategoriesBrandsApp.Models;

namespace EfCategoriesBrandsApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Brand> Brands { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=EfCategoriesBrandsDb;Trusted_Connection=True;");
        }
    }
}