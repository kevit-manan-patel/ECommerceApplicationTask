using System.ComponentModel.DataAnnotations;

namespace ECommerceApplicationTask.DTOs
{
    public class UpdateCartDTO
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}