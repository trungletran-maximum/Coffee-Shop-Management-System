using managecoffeeshop.Models;
using managecoffeeshop.Models.Momo;

namespace managecoffeeshop.Services.Momo
{
    public interface IMomoService 
    {
        Task<MomoCreatePaymentResponseModel> CreatePaymentMomo(OrderInfo model);
        MomoExcuteResponseModel PaymentExecuteAsync(IQueryCollection collection);
    }
}
