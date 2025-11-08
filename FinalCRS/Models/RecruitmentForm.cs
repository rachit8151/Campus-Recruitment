using System.ComponentModel.DataAnnotations;

namespace FinalCRS.Models
{
    public class RecruitmentForm
    {
        [Key]
        public int Id { get; set; } // Primary Key
        public string FormLink { get; set; }
        public bool IsVisibleToCompany { get; set; } // Control visibility
        public DateTime SubmissionDate { get; set; }
    }
}
