using System.ComponentModel.DataAnnotations;

namespace FinalCRS.Models
{
    public class ForgotPassword
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
