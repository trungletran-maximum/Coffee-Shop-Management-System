using managecoffeeshop.Models.EF;

namespace managecoffeeshop.Models.ViewModels
{
    public class ViewOrderVM
    {
        public Order Order { get; set; }
        public List<OrderDetail> OrderDetails { get; set; }
    }
}
