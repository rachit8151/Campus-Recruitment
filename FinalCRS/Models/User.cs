using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FinalCRS.Models;

namespace FinalCRS.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        [RegularExpression("Admin|HR|Student|TPO", ErrorMessage = "Invalid role")]
        public string Role { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties (optional, for one-to-one relations)
        public virtual Admin Admin { get; set; }
        
        public virtual CompanyDetail CompanyDetail { get; set; }
        public virtual Student Student { get; set; }
        public virtual TPO TPO { get; set; }
    }
}
