using System.ComponentModel.DataAnnotations;

namespace TechVault.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        [Required]
        public string Username { get; set; } = "";

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        [StringLength(500)]
        public string Comment { get; set; } = "";

        public int ProductId { get; set; }

        public Product? Product { get; set; }
    }
}