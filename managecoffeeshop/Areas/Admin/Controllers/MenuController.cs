using managecoffeeshop.Data;
using managecoffeeshop.Models.EF;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _dataContext;

        public MenuController(ApplicationDbContext dataContext)
        {
            _dataContext = dataContext;
        }
        [Area("Admin")]
        public IActionResult Index(int? categoryId)
        {
            // Có chọn category → lọc bình thường
            if (categoryId.HasValue)
            {
                var productsByCategory = _dataContext.Products
                    .Where(x => x.ProductCategoryId == categoryId)
                    .ToList();

                return View(productsByCategory);
            }

            // 🔥 CHƯA CHỌN CATEGORY
            // 1️⃣ Lấy category Cà phê
            var coffeeCategory = _dataContext.ProductCategories
                .FirstOrDefault(c => c.Name == "Cà phê");

            // 2️⃣ Lấy sản phẩm cà phê
            var coffeeProducts = new List<Product>();

            if (coffeeCategory != null)
            {
                coffeeProducts = _dataContext.Products
                    .Where(x => x.ProductCategoryId == coffeeCategory.Id)
                    .ToList();
            }

            // 3️⃣ Lấy các sản phẩm còn lại
            var otherProducts = _dataContext.Products
                .Where(x => coffeeCategory == null || x.ProductCategoryId != coffeeCategory.Id)
                .ToList();

            // 4️⃣ Gộp: Cà phê trước → các món khác sau
            var result = coffeeProducts
                .Concat(otherProducts)
                .ToList();

            return View(result);
        }
        [HttpGet]
        public IActionResult Search(string name, decimal? minPrice, decimal? maxPrice)
        {
            var products = _dataContext.Products.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                products = products.Where(x => x.ProductName.Contains(name));

            if (minPrice.HasValue)
                products = products.Where(x => x.PriceS >= minPrice);

            if (maxPrice.HasValue)
                products = products.Where(x => x.PriceS <= maxPrice);

            return PartialView("_ProductSearchResult", products.ToList());
        }
        public IActionResult OrderPreview()
        {
            return PartialView("_OrderPreview");
        }





        //public IActionResult Search(string name, decimal? minPrice, decimal? maxPrice)
        //{
        //    var products = _dataContext.Products.AsQueryable();

        //    // 🔎 Lọc theo tên
        //    if (!string.IsNullOrWhiteSpace(name))
        //    {
        //        name = name.Trim();
        //        products = products.Where(p => p.ProductName.Contains(name));
        //    }

        //    // 💰 Lọc theo giá
        //    if (minPrice.HasValue)
        //    {
        //        products = products.Where(p => p.PriceS >= minPrice.Value);
        //    }

        //    if (maxPrice.HasValue)
        //    {
        //        products = products.Where(p => p.PriceS <= maxPrice.Value);
        //    }

        //    return View("Index", products.ToList());
        //}
        [Area("Admin")]
        [HttpGet]
        public IActionResult Filter(string name, decimal? minPrice, decimal? maxPrice)
        {
            var products = _dataContext.Products.AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                products = products.Where(p => p.ProductName.Contains(name));

            if (minPrice.HasValue)
                products = products.Where(p => p.PriceS >= minPrice.Value);

            if (maxPrice.HasValue)
                products = products.Where(p => p.PriceS <= maxPrice.Value);

            return PartialView("_ProductList", products.ToList());
        }

    }

}
