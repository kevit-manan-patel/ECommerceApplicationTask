using System.ComponentModel.DataAnnotations;

namespace ECommerceApplicationTask.Models
{
    public class Cart
    {
        public int CartId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; } = null!;
        //null! means -> I know this property shouldn't be null, and I am assigning null right now, so please hide the warning because something else (like Entity Framework or a JSON deserializer) will fill it in before it gets used

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
            
    }
}


//Adding " ? " tells Entity Framework Core that the database column allows NULL which fights against the [Required] rule and makes your code confusing to read.