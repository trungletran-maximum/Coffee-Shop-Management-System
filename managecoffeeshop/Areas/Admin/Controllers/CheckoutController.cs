using managecoffeeshop.Data;
using managecoffeeshop.Models;
using managecoffeeshop.Models.EF;
using managecoffeeshop.Models.Momo;
using managecoffeeshop.Repository;
using managecoffeeshop.Services.Momo;
using managecoffeeshop.Services.Vnpay;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Security.Claims;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    public class CheckoutController : Controller
    {
        private IMomoService _momoService;
        private readonly IVnPayService _vnPayService;

        private readonly ApplicationDbContext _DataContext;
        public CheckoutController(ApplicationDbContext context)
        {
            _DataContext = context;
        }
        [Area("Admin")]
        [HttpPost]
        public async Task<IActionResult> Checkout(string paymentMethod, string PaymentMethod, string PaymentId, int? tableNumber,string orderType,string customerName,string customerPhone,string customerAddress)
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Name);
            if (userEmail == null)
                return RedirectToAction("Index");

            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart")
                            ?? new List<CartItemModel>();

            if (!cartItems.Any())
                return Json(new { success = false, message = "Giỏ hàng trống" });

            decimal grandTotal = cartItems.Sum(x => x.Price * x.Quantity);

            var orderItem = new Order
            {
                OrderCode = Guid.NewGuid().ToString(),
                UserName = userEmail,
                Status = paymentMethod == "COD" ? 1 : 0, // 0 = chờ thanh toán
                TotalAmount = grandTotal,
                OrderDate = DateTime.Now,
                PaymentMethod = paymentMethod ,



                TableNumber = tableNumber,
                OrderType = orderType,

                CustomerName = customerName,
                CustomerPhone = customerPhone,
                CustomerAddress = customerAddress
            };

            _DataContext.Orders.Add(orderItem);
            await _DataContext.SaveChangesAsync();

            foreach (var cart in cartItems)
            {
                _DataContext.OrderDetails.Add(new OrderDetail
                {
                    OrderId = orderItem.Id,
                    ProductId = cart.ProductId,
                    Price = cart.Price,
                    Size = cart.Size,
                    Quantity = cart.Quantity
                });
            }

            await _DataContext.SaveChangesAsync();
            int rewardPoint = (int)(grandTotal / 10000);

            var customer = await _DataContext.Customers
                .FirstOrDefaultAsync(c => c.Phone == customerPhone);

            if (customer == null)
            {
                
                customer = new Customer
                {
                    Phone = customerPhone,
                    Name = customerName,
                    Address = customerAddress,
                    Point = rewardPoint,
                    CreatedAt = DateTime.Now
                };

                _DataContext.Customers.Add(customer);
            }
            else
            {
               
                customer.Point += rewardPoint;
                customer.Name = customerName;
                customer.Address = customerAddress;
            }

            await _DataContext.SaveChangesAsync();
            HttpContext.Session.Remove("Cart");

            // COD → hoàn tất
            if (paymentMethod == "COD")
                return RedirectToAction("Index", "Order", new { area = "Admin" });

            // ONLINE → chuyển sang Payment
            return RedirectToAction("CreatePaymentMomo", "Payment",
                new { amount = grandTotal, orderId = orderItem.OrderCode });
        }

        
        [HttpGet]
        public async Task<IActionResult> PaymentCallBack(MomoExcuteResponseModel model)
        {



            var requestQuery = HttpContext.Request.Query;

            var response = _momoService.PaymentExecuteAsync(HttpContext.Request.Query);
            // Lấy Email của người dùng đang đăng nhập
            var userEmail = User.FindFirstValue(ClaimTypes.Email);

            // Nếu không tìm thấy Email (NULL) hoặc rỗng, dùng một giá trị mặc định/thay thế
            var fullNameValue = string.IsNullOrEmpty(userEmail)
                                ? "trungltm22@uef.edu.vn"
                                : userEmail;
            //    // Nếu giao dịch KHÔNG thành công (resultCode != 0)
            if (requestQuery["resultCode"] != "0")
            {
                var newMomoInsert = new MomoExcuteResponseModel
                {
                    OrderId = requestQuery["orderId"],
                    FullName = fullNameValue,
                    Amount = requestQuery["amount"].ToString(),
                    OrderInfo = requestQuery["orderInfo"],
                    DatePaid = DateTime.Now
                };

                _DataContext.Add(newMomoInsert);
                await _DataContext.SaveChangesAsync();
                //var PaymentMethod = "MOMO";
                //await Checkout(requestQuery["orderId"], PaymentMethod);

               

                TempData["error"] = "Thanh toán MoMo thành công";
            }
            else
            {
                TempData["success"] = "Đã hủy giao dịch Momo";
                return RedirectToAction("Index", "Cart", new { area = "Admin" });
            }

            //        // Thanh toán THÀNH CÔNG → tiến hành đặt hàng
            //        await Checkout(requestQuery["orderId"]);
            //    TempData["success"] = "Thanh toán thành công!";

            return View(response);
        }
        private int CalculateRewardPoint(decimal totalAmount)
        {
            return (int)(totalAmount / 10000);
        }
        [HttpGet]
        public async Task<IActionResult> GetCustomerPoint(string phone)
        {
            if (string.IsNullOrEmpty(phone))
                return Json(new { success = false });

            var customer = await _DataContext.Customers
                .FirstOrDefaultAsync(c => c.Phone == phone);

            if (customer == null)
            {
                return Json(new
                {
                    success = true,
                    point = 0,
                    isNew = true
                });
            }

            return Json(new
            {
                success = true,
                point = customer.Point,
                isNew = false,
                name = customer.Name
            });
        }
        

    }
}
