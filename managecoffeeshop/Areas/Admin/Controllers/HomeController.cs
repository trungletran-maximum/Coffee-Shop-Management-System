using managecoffeeshop.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        [Area("Admin")]
        public IActionResult Index()
        {
            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);
            var count_product = _context.Products.Count();
            ViewBag.CountProduct = count_product;
            // 📦 Query chung cho hôm nay
            var todayOrders = _context.Orders
                .Where(o => o.OrderDate >= today
                         && o.OrderDate < tomorrow
                         && o.Status == 1);

            // 🧾 Danh sách đơn hôm nay
            ViewBag.TodayOrders = todayOrders
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            // 🔢 Số đơn hôm nay
            ViewBag.CountTodayOrders = ViewBag.TodayOrders.Count;

            // 💰 Doanh thu hôm nay
            ViewBag.RevenueToday = todayOrders
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;

            return View();
        }

    }
}
