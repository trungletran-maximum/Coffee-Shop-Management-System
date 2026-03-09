using managecoffeeshop.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class DashBoardController : Controller
    {
        private readonly ApplicationDbContext _Datacontext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public DashBoardController(ApplicationDbContext datacontext, IWebHostEnvironment webHostEnvironment)
        {
            _Datacontext = datacontext;
            _webHostEnvironment = webHostEnvironment;
        }

        [Area("Admin")]
        public IActionResult Index()
        {
            var count_product = _Datacontext.Products.Count();
            var count_productcategory = _Datacontext.ProductCategories.Count();
            var count_order = _Datacontext.Orders.Count();
            var count_user = _Datacontext.Users.Count();
            ViewBag.CountProduct = count_product;
            ViewBag.CountOrder = count_order;
            ViewBag.CountProductCategory = count_productcategory;
            ViewBag.CountUser = count_user;
            return View();
        }
        [Area("Admin")]
        public IActionResult Revenue()
        {
            return View();
        }

        [HttpGet]
        public IActionResult GetRevenueByDate(string fromDate, string toDate)
        {
            DateTime from = DateTime.ParseExact(fromDate, "yyyy-MM-dd", null);
            DateTime to = DateTime.ParseExact(toDate, "yyyy-MM-dd", null)
                                   .AddDays(1).AddTicks(-1);

            var data = _Datacontext.Orders
                .Where(o => o.OrderDate >= from && o.OrderDate <= to)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    Revenue = g.Sum(x => x.TotalAmount)
                })
                .OrderBy(x => x.Date)
                .ToList();

            return Json(new
            {
                labels = data.Select(x => x.Date.ToString("dd/MM/yyyy")),
                values = data.Select(x => x.Revenue)
            });
        }




        [HttpGet]
        public IActionResult OrderStatistic()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetOrderChart(int days)
        {
            var startDate = DateTime.Now.AddDays(-days);

            var data = _Datacontext.Orders
                .Where(o => o.OrderDate >= startDate)
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalOrders = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToList();

            return Json(new
            {
                labels = data.Select(x => x.Date.ToString("dd/MM")).ToList(),
                values = data.Select(x => x.TotalOrders).ToList()
            });
        }

        // 🔍 ACTION TEST ROUTE (RẤT QUAN TRỌNG KHI DEBUG)
        [HttpGet]
        public IActionResult Test()
        {
            return Content("Dashboard Admin OK");
        }
        [HttpGet]
        public IActionResult GetOrderChartByDate(DateTime? fromDate, DateTime? toDate, int? month, int? year)
        {
            var query = _Datacontext.Orders.AsQueryable();

            // 🔹 Lọc theo khoảng ngày
            if (fromDate.HasValue && toDate.HasValue)
            {
                var start = fromDate.Value.Date;
                var end = toDate.Value.Date.AddDays(1).AddTicks(-1);

                query = query.Where(o => o.OrderDate >= start && o.OrderDate <= end);
            }

            // 🔹 Lọc theo tháng + năm
            else if (month.HasValue && year.HasValue)
            {
                query = query.Where(o =>
                    o.OrderDate.Month == month.Value &&
                    o.OrderDate.Year == year.Value);
            }

            var data = query
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new
                {
                    Date = g.Key,
                    TotalOrders = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToList();

            return Json(new
            {
                labels = data.Select(x => x.Date.ToString("dd/MM")).ToList(),
                values = data.Select(x => x.TotalOrders).ToList()
            });
        }



    }


}

