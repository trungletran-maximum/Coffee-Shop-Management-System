 using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace managecoffeeshop.Models.EF
{
    [Table("tb_Order")]
    public class Order
    {
        public Order() { this.OrderDetails = new HashSet<OrderDetail>(); }
        [Key]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int TableId { get; set; }
        public int? TableNumber { get; set; }
        [StringLength(100)]
        public string CustomerName { get; set; }

        [StringLength(15)]
        public string CustomerPhone { get; set; }

        [StringLength(255)]
        public string CustomerAddress { get; set; }
        public string OrderType { get; set; }
        public string UserName { get; set; }
        public string OrderCode { get; set; }
        
        public string Address { get; set; }
        public string Quantity { get; set; }
        
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int Status { get; set; }
        public string PaymentMethod { get; set; }
        public int EarnedPoint { get; set; }
        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public List<Product> Products { get; set; }
        public ICollection<OrderDetail> OrderDetails { get; set; }
    }
}
