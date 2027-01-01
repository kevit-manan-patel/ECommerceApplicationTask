using System.ComponentModel.DataAnnotations;

namespace ECommerceApplicationTask.DTOs
{
    public class ProductDTO
    {
        public int ProductId { get; set; }

        [MaxLength(50)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 100000)]
        public Decimal ProductPrice { get; set; }

        [Required]
        [MaxLength(800)]
        public string ProductDescription { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [Range(0, 5)]
        public Decimal? ProductRating { get; set; }
    }
}
