using managecoffeeshop.Data;
using managecoffeeshop.Models.EF;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller

    {

        private readonly ApplicationDbContext dbContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            dbContext = context;
            _webHostEnvironment = webHostEnvironment;
        }
        [Area("Admin")]
        public async Task<IActionResult> Index()
        {

            return View(await dbContext.Products.OrderByDescending(p => p.Id).Include(p => p.ProductCategory).ToListAsync());

        }
        [Area("Admin")]
        [HttpGet]
        public IActionResult create()
        {
            ViewBag.ProductCategories = new SelectList(dbContext.ProductCategories, "Id", "Name");
            return View();
        }
        [Area("Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            
            ViewBag.ProductCategories = new SelectList(
                dbContext.ProductCategories, "Id", "Name", product.ProductCategoryId);

            
            if (ModelState.IsValid)
            {
                product.Slug = product.ProductName.Replace(" ", "-");
                var slug = await dbContext.Products.FirstOrDefaultAsync(p => p.Slug == product.Slug);
                if(slug != null)
                {
                    return View(product);
                }
                

            }
            if (product.ImageUpload != null)
            {
                string uploadDir = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/images");
                string imageName = Guid.NewGuid().ToString() + "_" + product.ImageUpload.FileName;
                string filePath = Path.Combine(uploadDir, imageName);

                FileStream fs = new FileStream(filePath, FileMode.Create);
                await product.ImageUpload.CopyToAsync(fs);
                fs.Close();
                product.Image = imageName;
            }

            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync();

            TempData["success"] = "Thêm sản phẩm thành công";
            return RedirectToAction("Index", "Products", new { area = "Admin" });
            

        }
        [Area("Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var item = await dbContext.Products
                .FirstOrDefaultAsync(x => x.Id == id);

            if (item == null)
                return NotFound();

            ViewBag.ProductCategories = new SelectList(
                await dbContext.ProductCategories.ToListAsync(),
                "Id",
                "Name",
                item.ProductCategoryId);

            return View(item);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Area("Admin")]
        public async Task<IActionResult> Edit(Product model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductCategories = new SelectList(
                    await dbContext.ProductCategories.ToListAsync(),
                    "Id",
                    "Name",
                    model.ProductCategoryId);

                return View(model);
            }

            // Lấy dữ liệu cũ từ DB
            var item = await dbContext.Products.FindAsync(model.Id);
            if (item == null)
                return NotFound();

            // Update từng field 
            item.ProductName = model.ProductName;
            
            item.ProductCategoryId = model.ProductCategoryId;
            
            
            item.Price = model.Price;
            item.PriceS = model.PriceS;
            item.PriceM = model.PriceM;
            

            // Nếu có upload ảnh mới
            if (model.ImageUpload != null)
            {
                var fileName = Path.GetFileName(model.ImageUpload.FileName);
                var path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/uploads/images",
                    fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await model.ImageUpload.CopyToAsync(stream);
                }

                item.Image = fileName;
            }

            await dbContext.SaveChangesAsync();

            return RedirectToAction("Index", "Products", new { area = "Admin" });
        }


        [HttpPost]
        [Area("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            // Tìm sản phẩm theo id
            var item = await dbContext.Products.FindAsync(id);

            if (item == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
            }

            // Xóa sản phẩm
            dbContext.Products.Remove(item);
            await dbContext.SaveChangesAsync();

            return Json(new { success = true, message = "Xóa sản phẩm thành công" });
        }

    }
}

