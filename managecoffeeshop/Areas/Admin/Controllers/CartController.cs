using managecoffeeshop.Data;
using managecoffeeshop.Models;
using managecoffeeshop.Models.EF;
using managecoffeeshop.Models.ViewModels;
using managecoffeeshop.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.Controllers
{
    public class CartController : Controller
    {

        private readonly ApplicationDbContext _dbContext;
        public CartController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        [Area("Admin")]
        public ActionResult Index()
        {
            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart")
                            ?? new List<CartItemModel>();

            CartItemViewModel cartVM = new()
            {
                CartItems = cartItems,
                GrandTotal = cartItems.Sum(x => x.Total)
            };

            return View(cartVM);
        }
       


        [Area("Admin")]
        [HttpPost]
        
        public async Task<IActionResult> Add(int id, string size = "S", int quantity = 1)
        {
            if (quantity <= 0)
                quantity = 1;

            Product product = await _dbContext.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            List<CartItemModel> cart =
                HttpContext.Session.GetJson<List<CartItemModel>>("Cart")
                ?? new List<CartItemModel>();

            // 🔥 kiểm tra theo ProductId + Size
            CartItemModel cartItem = cart.FirstOrDefault(c =>
                c.ProductId == id && c.Size == size);

            if (cartItem == null)
            {
                var newItem = new CartItemModel(product, size);
                newItem.Quantity = quantity;   // ✅ gán đúng quantity
                cart.Add(newItem);
            }
            else
            {
                cartItem.Quantity += quantity; // ✅ cộng theo số lượng chọn
            }

            HttpContext.Session.SetJson("Cart", cart);
            TempData["success"] = "☕ Thêm vào giỏ hàng thành công!";

            return Redirect(Request.Headers["Referer"].ToString());
        }

        //public async Task<IActionResult> Add(int id, string size = "S",int quantity)
        //{
        //    Product product = await _dbContext.Products.FindAsync(id);

        //    if (product == null)
        //        return NotFound();

        //    List<CartItemModel> cart =
        //        HttpContext.Session.GetJson<List<CartItemModel>>("Cart")
        //        ?? new List<CartItemModel>();

        //    // 🔥 kiểm tra theo ProductId + Size
        //    CartItemModel cartItem = cart.FirstOrDefault(c =>
        //        c.ProductId == id && c.Size == size);

        //    if (cartItem == null)
        //    {
        //        cart.Add(new CartItemModel(product, size));
        //    }
        //    else
        //    {
        //        cartItem.Quantity += 1;
        //    }

        //    HttpContext.Session.SetJson("Cart", cart);
        //    TempData["success"] = "Add Product to cart successfully!";

        //    return Redirect(Request.Headers["Referer"].ToString());
        //}


        [Area("Admin")]
        
        public IActionResult Decrease(int productId, string size)
        {
            var cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart")
                       ?? new List<CartItemModel>();

            var cartItem = cart.FirstOrDefault(c =>
                c.ProductId == productId && c.Size == size);

            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                }
                else
                {
                    // Xóa đúng dòng Product + Size
                    cart.RemoveAll(c =>
                        c.ProductId == productId && c.Size == size);
                }
            }

            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("Cart");
            }
            else
            {
                HttpContext.Session.SetJson("Cart", cart);
            }

            return RedirectToAction("Index", "Menu", new { area = "Admin" });
        }

        [Area("Admin")]
        public IActionResult Increase(int productId, string size)
        {
            var cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart")
                       ?? new List<CartItemModel>();

            var cartItem = cart.FirstOrDefault(c =>
                c.ProductId == productId && c.Size == size);

            if (cartItem != null)
            {
                cartItem.Quantity++;
            }

            HttpContext.Session.SetJson("Cart", cart);

            return RedirectToAction("Index", "Menu", new { area = "Admin" });
        }

        [Area("Admin")]
        public async Task<IActionResult> Remove(int id)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart");
            cart.RemoveAll(p=>p.ProductId == id);
            if (cart.Count == 0) 
            {
                HttpContext.Session.Remove("Cart");
            }
            else
            {
                HttpContext.Session.SetJson("Cart",cart);
            }
            return RedirectToAction("Index", "Menu", new { area = "Admin" });
        }
        public async Task<IActionResult> Clear (int id)
        {
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Index", "Menu", new { area = "Admin" });
        }
    }
}
