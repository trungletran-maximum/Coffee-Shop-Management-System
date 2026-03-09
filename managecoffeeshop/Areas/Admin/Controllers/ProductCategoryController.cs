using managecoffeeshop.Data;
using managecoffeeshop.Models.EF;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace managecoffeeshop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductCategoryController : Controller
    {
        private readonly ApplicationDbContext dbContext;
        public ProductCategoryController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        [Area("Admin")]
        public async Task<IActionResult> Index()
        {
            var categories = dbContext.ProductCategories.ToList();
            return View(categories);
        }
        [Area("Admin")]
        [HttpGet]
        public ActionResult Add()
        {
            return View();
        }
        [Area("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ProductCategory model)
        {
            if (ModelState.IsValid)
            {
                

                dbContext.ProductCategories.Add(model);
                await dbContext.SaveChangesAsync();

                return RedirectToAction("Index", "ProductCategory", new { area = "Admin" });
            }

            
            return View(model);
        }
        [Area("Admin")]
        [HttpGet]
        public async Task<IActionResult> edit(int id)
        {
            var category = await dbContext.ProductCategories.FindAsync(id);
            return View(category);
        }
        [HttpPost]
        public async Task<IActionResult> edit(ProductCategory viewModel)
        {
            var category = await dbContext.ProductCategories.FindAsync(viewModel.Id);
            if (category is not null)
            {
                category.Name = viewModel.Name;
                category.Description = viewModel.Description;
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index", "ProductCategory", new { area = "Admin" });
        }
        [Area("Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(ProductCategory viewModel)
        {
            var category = await dbContext.ProductCategories.FirstOrDefaultAsync(x => x.Id == viewModel.Id);

            if (category == null)
            {
                return Json(new { success = false });
            }

            dbContext.ProductCategories.Remove(category);
            await dbContext.SaveChangesAsync();

            return Json(new { success = true });
        }


    }
}
