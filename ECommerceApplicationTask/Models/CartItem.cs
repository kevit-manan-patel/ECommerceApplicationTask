using System.ComponentModel.DataAnnotations;

namespace ECommerceApplicationTask.Models
{
    public class CartItem
    {

        public int CartItemId { get; set; }

        [Required]
        public int CartId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int CartItemQuantity { get; set; }


        public Cart? Cart { get; set; }

        public Product? Product { get; set; }
    }
}
