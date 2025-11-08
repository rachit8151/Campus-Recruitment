using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace FinalCRS.Models
{
    public class Round
    {
        public int RoundId { get; set; }

        public int CompanyId { get; set; }

        [Required]
        public string RoundName { get; set; }

        public DateTime ScheduledDate { get; set; } = DateTime.Now;

        public bool IsCompleted { get; set; } = false;

        public CompanyDetail Company { get; set; }
        public List<StudentRoundSelection> StudentRoundSelections { get; set; }
    }


}
