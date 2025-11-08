using System.ComponentModel.DataAnnotations;

namespace FinalCRS.Models
{
    public class Event
    {
   
    
        public int EventId { get; set; }
        [Required(ErrorMessage = "Title is required")]
        [RegularExpression("^[a-zA-Z ]+$", ErrorMessage = "Title must contain only letters and spaces")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Company Name is required")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Company Requirement is required")]
        public string CompanyRequirement { get; set; }

        [Required(ErrorMessage = "Event date is required")]
        [FutureDate(ErrorMessage = "Event date must be today or in the future")]
        public DateTime CreatedOn { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Please select at least one student")]
        public List<string> SelectedStudents { get; set; } = new List<string>();
        //public string Description { get; internal set; }
        //public string JobRole { get; internal set; }
    }
}
