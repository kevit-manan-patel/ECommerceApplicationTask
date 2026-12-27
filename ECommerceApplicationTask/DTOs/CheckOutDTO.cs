using System.ComponentModel.DataAnnotations;

namespace ECommerceApplicationTask.DTOs
{
    public class CheckoutDTO
    {
        [Required]
        public string ShippingAddress { get; set; } = string.Empty;
    }
}