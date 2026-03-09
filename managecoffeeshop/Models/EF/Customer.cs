using System.ComponentModel.DataAnnotations;

namespace managecoffeeshop.Models.EF
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string Phone { get; set; } = null!;

        public string? Name { get; set; }
        public string? Address { get; set; }
        public int Point { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
