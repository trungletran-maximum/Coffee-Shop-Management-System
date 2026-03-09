using managecoffeeshop.Models.EF;

namespace managecoffeeshop.Models.ViewModels
{
    public class ProductMenuVM
    {
        public List<ProductCategory> ProductCategories { get; set; }
        public List<Product> Products { get; set; }
        public int? OrderId { get; set; }
    }
}
