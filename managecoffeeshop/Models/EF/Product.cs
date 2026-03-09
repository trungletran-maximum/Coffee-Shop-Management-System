using managecoffeeshop.Data.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;

namespace managecoffeeshop.Models.EF
{
    [Table("tb_Product")]
    public class Product
    {
        
        [Key]
        [DatabaseGeneratedAttribute(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required, MinLength(4, ErrorMessage = "Hãy nhập tên món nước")]
        public string ProductName { get; set; }
        public string? Image { get; set; }
        public string Slug { get; set; }
        public decimal Price { get; set; }
        public decimal PriceS { get; set; }
        public decimal PriceM { get; set; }
        public string? size { get; set; }
        public string? ImageUrl { get; set; }
        public int ProductCategoryId { get; set; }
        public virtual ProductCategory ProductCategory { get; set; }
        [NotMapped]
        [FileExtension]
        public IFormFile ImageUpload { get; set; }
       
        public virtual ICollection<ProductImage>? ProductImage { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        
    }
}
