using System.ComponentModel.DataAnnotations;

namespace ECommerceApplicationTask.Models
{
    public class Order
    {
        
        public int OrderId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public Decimal TotalOrderAmount { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrderStatus { get; set; } = "Pending";

        [Required]
        [MaxLength(250)]
        public string ShippingAddress { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    }

    //• Writing = null!; uses the null-forgiving operator (!). You are essentially telling the compiler: "I know this starts out null right when the object is created in memory, so stop warning me—I promise I will fill it in with a real string before I save or use it."

}
