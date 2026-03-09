using managecoffeeshop.Models.EF;

namespace managecoffeeshop.Models
{
    public class CartItemModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        public int Quantity { get; set; }

        // Size khách chọn: "S", "M"
        public string Size { get; set; }

        // Giá theo size
        public decimal PriceS { get; set; }
        public decimal PriceM { get; set; }

        // Giá bán (nếu có khuyến mãi)
        public decimal PriceSales { get; set; }

        // Giá hiện tại theo size
        public decimal Price
        {
            get
            {
                return Size == "M" ? PriceM : PriceS;
            }
        }

        // Tổng tiền cho sản phẩm này
        public decimal Total
        {
            get { return Price * Quantity; }
        }

        public string Image { get; set; }

        public CartItemModel() { }

        public CartItemModel(Product product, string size ="S")
        {
            ProductId = product.Id;
            ProductName = product.ProductName;

            PriceS = product.PriceS;
            PriceM = product.PriceM;
            
            Size = size;
            Quantity = 1;
            Image = product.Image;
        }
    }
}
