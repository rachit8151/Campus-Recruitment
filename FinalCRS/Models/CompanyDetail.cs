using System.ComponentModel.DataAnnotations;
using FinalCRS.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalCRS.Models
{
    public class CompanyDetail
    {
        // Primary Key
        [Key]
        public int CompanyId { get; set; } // Unique identifier for the company
        //public int CompanyId { get; internal set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }
        // Company Details
        [Required]
        public string Name { get; set; } // Company name
        public string CompanyName { get; set; }
        public string? ContactPerson { get; set; } // HR's contact person
        public string? Designation { get; set; } // HR's designation or role
        public string? ContactNo { get; set; } // HR contact number
        public string? EmailAddress { get; set; } // Company email address

        public string? Address { get; set; } // Company address
        public string? Industry { get; set; } // Industry type, optional

        public string? JobLocation { get; set; } // Job location, optional
        public string? JobRole { get; set; } // Job role, optional

        [Url]
        public string? WebsiteURL { get; set; } // Company website URL

        public string? RequiredDegree { get; set; } // Education qualification for vacancies
        public string? Requirements { get; set; } // Additional job requirements

        public int? Vacancies { get; set; } // Open positions
        public decimal? AnnualPackage { get; set; } // Package offered
        public int? BondDurationYears { get; set; } // Bond duration (if applicable)

        public string? LogoPath { get; set; } // Path to company logo, optional

        // Additional Information
        public string? AdditionalInformation { get; set; } // Extra details or notes

        // Relationship
        public List<Student> Students { get; set; } // Navigation property for students
    }
}
