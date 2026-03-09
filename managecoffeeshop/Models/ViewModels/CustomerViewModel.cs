using System.ComponentModel.DataAnnotations;

namespace managecoffeeshop.Models.ViewModels
{
    public class CustomerViewModel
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
