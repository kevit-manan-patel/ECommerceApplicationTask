using System.ComponentModel.DataAnnotations;

namespace ECommerceApplicationTask.DTOs
{
    public class LoginDTO
    {

        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}
