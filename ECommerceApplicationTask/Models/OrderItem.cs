using System.ComponentModel.DataAnnotations;

namespace ECommerceApplicationTask.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Range(1,int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0.01, 100000)]
        public decimal UnitPrice { get; set; }

        //Navigation Properties

        public Order? Order { get; set; }

        public Product ? Product { get; set; }


    }
}
