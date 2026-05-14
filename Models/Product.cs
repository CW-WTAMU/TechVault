using System.ComponentModel.DataAnnotations;

namespace TechVault.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = "";

        [Required]
        [StringLength(300)]
        public string Description { get; set; } = "";

        [Required]
        public string Category { get; set; } = "";

        [Range(1, 10000)]
        public double Price { get; set; }

        public string ImageUrl { get; set; } = "";

        public string Manufacturer { get; set; } = "";

        public List<Review> Reviews { get; set; } = new();
    }
}