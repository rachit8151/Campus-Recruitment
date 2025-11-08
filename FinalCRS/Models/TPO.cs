using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalCRS.Models
{
    public class TPO
    {
        [Key]
        public int TpoId { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public virtual User User { get; set; }

        [Required]
        public string? Name { get; set; }
        public string? ContactNo { get; set; }
        public string? PhotoPath { get; set; }
    }
}
