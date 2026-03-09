using managecoffeeshop.Data;
using managecoffeeshop.Models;
using managecoffeeshop.Models.Momo;
using managecoffeeshop.Models.Vnpay;
using managecoffeeshop.Services.Momo;
using managecoffeeshop.Services.Vnpay;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;

namespace managecoffeeshop.Areas.Admin.Controllers
{
    public class PaymentController : Controller
    {
        private IMomoService _momoService;
        private readonly IVnPayService _vnPayService;

        private readonly ApplicationDbContext _dataContext;

        public PaymentController(IMomoService momoService,  ApplicationDbContext context, IVnPayService vnPayService)
        {
            _vnPayService = vnPayService;
            _momoService = momoService;
            
            _dataContext = context;

        }
        [Area("Admin")]

        [HttpPost]

        public async Task<IActionResult> CreatePaymentMomo(OrderInfo model)

        {

            var response = await _momoService.CreatePaymentMomo(model);
            if (string.IsNullOrEmpty(response.PayUrl))
            {
                return Content("Lỗi: Không nhận được PayUrl từ Momo API.");
            }

            return Redirect(response.PayUrl);

        }
        [Area("Admin")]
        [HttpPost]
        public IActionResult CreatePaymentUrlVnpay(PaymentInformationModel model)
        {
            var url = _vnPayService.CreatePaymentUrl(model, HttpContext);

            return Redirect(url);
        }
        //[HttpPost]
        //public IActionResult CreatePaymentUrlVnpay(PaymentInformationModel model)
        //{
        //    var url = _vnPayService.CreatePaymentUrl(model, HttpContext);

        //    return Redirect(url);
        //}

        [HttpGet]

        public async Task<IActionResult> PaymentCallBack()

        {
            var requestQuery = HttpContext.Request.Query;

            var response = _momoService.PaymentExecuteAsync(HttpContext.Request.Query);

            //Nếu giao dịch KHÔNG thành công(resultCode != 0)
            if (requestQuery["resultCode"] != "0")
            {
                var newMomoInsert = new MomoExcuteResponseModel
                {
                    OrderId = requestQuery["orderId"],
                    FullName = User.FindFirstValue(ClaimTypes.Email),
                    Amount = Convert.ToDecimal(requestQuery["amount"]).ToString(),
                    OrderInfo = requestQuery["orderInfo"],
                    DatePaid = DateTime.Now
                };

                _dataContext.Add(newMomoInsert);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Đã hủy giao dịch Momo";
                return RedirectToAction("Index", "Cart");
            }

            // Thanh toán THÀNH CÔNG → tiến hành đặt hàng
            await Checkout(requestQuery["orderId"]);
            TempData["success"] = "Thanh toán thành công!";

            return View(response);

        }
        //THÊM HÀM NÀY
        private async Task Checkout(string orderId)
        {
            // TODO: code xử lý đặt hàng
            await Task.CompletedTask;
        }

    }
}
