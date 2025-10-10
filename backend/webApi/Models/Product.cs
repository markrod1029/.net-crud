using System.ComponentModel.DataAnnotations;

namespace webApi.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string name { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string category { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue)]
        public decimal price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int stock { get; set; } = 0; 

        [Required]
        [Range(0, int.MaxValue)]
        public int sales { get; set; } = 0; 

        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        //public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
