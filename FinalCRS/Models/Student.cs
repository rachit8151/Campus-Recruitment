using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using FinalCRS.Models;

namespace FinalCRS.Models
{
    public class Student
    {
        // Primary Key
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int StudentId { get; set; }

        // User Information
        [ForeignKey("User")]
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public string? Name { get; set; } // First Name or Full Name
        [Required]
        [EmailAddress]
        public string PersonalEmail { get; set; }
        public bool? HasReceivedRequest { get; set; } // True if request sent
        public bool? IsInterested { get; set; }

        [Phone]
        public string Contact { get; set; }

        // Address and Location
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
        public string? State { get; set; }
        public string? Pincode { get; set; }

        // Academic Details
        public string? Institute { get; set; }
        public string? Degree { get; set; }
        public string? Department { get; set; }
        public int? Year { get; set; }
        public string? EnrolYear { get; set; }

        public string? Technology { get; set; } // From StudentDetail

        
        public string? EnrollmentNumber { get; set; } // From StudentEducationDetail
        public string? TenthGrade { get; set; }
        public string? TwelfthGrade { get; set; }
        public double? FourthSemester { get; set; }
        public double? FifthSemester { get; set; }
        public double? SixthSemester { get; set; }
        public double? SeventhSemester { get; set; }
        public double? EighthSemester { get; set; }
        public string? OverallPercentage { get; set; }

        // Professional Details
        public int? ExperienceInMonths { get; set; }
        public int? Backlog { get; set; }

        // Gender and Additional Details
        public DateTime? DOB { get; set; }
        public string? Gender { get; set; }
        public string? PhotoPath { get; set; }

        // Status Flags
        [Required]
        public bool Flag { get; set; } = false;
        public string? ResultStatus { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public string? ResumePath { get; internal set; }
       // public List<PlacementRequest> PlacementRequests { get; set; }
        public ICollection<StudentRoundSelection> StudentRoundSelections { get; set; }

    }
}
