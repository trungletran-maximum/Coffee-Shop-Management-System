using managecoffeeshop.Models.EF;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.Data
{
    public class SeedData
    {
        public static void SeedingData(ApplicationDbContext _context)
        {
            _context.Database.Migrate();
            if (!_context.Products.Any())
            {
                ProductCategory Tea = new ProductCategory { Name = "Tea", Slug = "Tea", Description = "danh muc" };
                _context.Products.AddRange(
                    new Product {ProductName = "Trà Đá", Slug="Trà Đá", Image="", ProductCategory = Tea, Price = 20000, PriceM = 25000, PriceS = 30000, }
                );
                _context.SaveChanges();
            }
        }
    }
}