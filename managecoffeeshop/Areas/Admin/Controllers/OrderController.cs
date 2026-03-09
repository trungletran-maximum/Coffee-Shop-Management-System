using managecoffeeshop.Data;
using managecoffeeshop.Models.EF;
using managecoffeeshop.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Staff")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            var items = await _context.Orders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .ToListAsync();

            return View(items);
        }
        [Area("Admin")]
        [HttpGet]
        public IActionResult Create()
        {


            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List<OrderDetail> orderDetails)
        {
            if (orderDetails == null || !orderDetails.Any())
            {
                ModelState.AddModelError("", "Đơn hàng không có sản phẩm");
                return RedirectToAction("Create");
            }

            // Tạo đơn hàng
            var order = new Order
            {
                OrderDate = DateTime.Now,
                Status = 1,
                TotalAmount = orderDetails.Sum(x => x.Price * x.Quantity)
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Lưu chi tiết đơn
            foreach (var item in orderDetails)
            {
                item.OrderId = order.Id;
                _context.OrderDetails.Add(item);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Success", new { id = order.Id });
        }

        // Trang thông báo thành công
        public IActionResult Success(int id)
        {
            var order = _context.Orders
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
                .FirstOrDefault(x => x.Id == id);

            return View(order);
        }
        [Area("Admin")]
        public async Task<IActionResult> ViewOrder(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
                return NotFound();

            var vm = new ViewOrderVM
            {
                Order = order,
                OrderDetails = order.OrderDetails.ToList()
            };

            return View(vm);
        }

        [Area("Admin")]
        [HttpGet]
        public IActionResult RevenueChart()
        {
            var last7Days = Enumerable.Range(0, 7)
                .Select(i => DateTime.Now.Date.AddDays(-i))
                .OrderBy(date => date)
                .ToList();

            var revenueData = _context.Orders
                .Where(o => o.Status == 1) // Lọc đơn đã thanh toán
                .AsEnumerable() // Chuyển về bộ nhớ để xử lý Date
                .Where(o => o.OrderDate.Date >= last7Days.First())
                .GroupBy(o => o.OrderDate.Date)
                .Select(g => new
                {
                    Date = g.Key.ToString("dd/MM"),
                    Total = g.Sum(x => x.TotalAmount) // Tính tổng từ TotalAmount
                })
                .ToList();

            // Khớp dữ liệu với đủ 7 ngày (ngày nào không có đơn thì = 0)
            var labels = last7Days.Select(d => d.ToString("dd/MM")).ToArray();
            var values = last7Days.Select(d =>
                revenueData.FirstOrDefault(r => r.Date == d.ToString("dd/MM"))?.Total ?? 0
            ).ToArray();

            ViewBag.Labels = labels;
            ViewBag.Values = values;

            return View();
        }
        public IActionResult OrderPreview()
        {
            return PartialView("_OrderPreview");
        }
        //public IActionResult GetRevenueChart(int days)
        //{
        //    DateTime fromDate = DateTime.Now.Date.AddDays(-days + 1);

        //    var data = _Datacontext.Orders
        //        .Where(o => o.Status == 1 && o.OrderDate.Date >= fromDate)
        //        .GroupBy(o => o.OrderDate.Date)
        //        .Select(g => new
        //        {
        //            Date = g.Key,
        //            Total = g.Sum(x => x.TotalAmount)
        //        })
        //        .ToList();

        //    var allDays = Enumerable.Range(0, days)
        //        .Select(i => fromDate.AddDays(i))
        //        .ToList();

        //    var labels = allDays.Select(d => d.ToString("dd/MM")).ToList();
        //    var values = allDays.Select(d =>
        //        data.FirstOrDefault(x => x.Date == d)?.Total ?? 0
        //    ).ToList();

        //    return Json(new
        //    {
        //        labels,
        //        values
        //    });
        //}
    }
    //public IActionResult RevenueChart()
    //{
    //    return View();
    //}
    //[Area("Admin")]
    //// 2️⃣ Action trả dữ liệu cho Chart (Ajax)
    //[HttpGet]
    //public IActionResult GetRevenueChart(int days)
    //{
    //    DateTime fromDate = DateTime.Now.Date.AddDays(-days + 1);

    //    var data = _Datacontext.Orders
    //        .Where(o => o.Status == 1 && o.OrderDate.Date >= fromDate)
    //        .GroupBy(o => o.OrderDate.Date)
    //        .Select(g => new
    //        {
    //            Date = g.Key,
    //            Total = g.Sum(x => x.TotalAmount)
    //        })
    //        .ToList();

    //    var allDays = Enumerable.Range(0, days)
    //        .Select(i => fromDate.AddDays(i))
    //        .ToList();

    //    var labels = allDays.Select(d => d.ToString("dd/MM")).ToList();
    //    var values = allDays.Select(d =>
    //        data.FirstOrDefault(x => x.Date == d)?.Total ?? 0
    //    ).ToList();

    //    return Json(new
    //    {
    //        labels,
    //        values
    //    });
    //}
//    if (orderType == "AT_SHOP" && tableNumber == null)
//    return BadRequest("Thiếu số bàn");

//if (orderType == "DELIVERY" &&
//   (string.IsNullOrEmpty(customerName)
//    || string.IsNullOrEmpty(customerPhone)
//    || string.IsNullOrEmpty(customerAddress)))
//    return BadRequest("Thiếu thông tin giao hàng");

}

