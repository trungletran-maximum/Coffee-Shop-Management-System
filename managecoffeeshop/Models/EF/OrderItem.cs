using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace managecoffeeshop.Models.EF
{
    [Table("tb_OrderItem")]
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public string Size { get; set; }
        public string Quantity { get; set; }
        public decimal PriceS { get; set; }
        public decimal PriceM { get; set; }
        public decimal Price { get; set; }
        public Order Order { get; set; }
    }
}
