namespace FinalCRS.Controllers
{
    public class StudentViewModel
    {
        public int StudentId { get; set; }
        public string Email { get; set; }              // From related User
        public string PersonalEmail { get; set; }
        public string Name { get; set; }
        public bool? HasReceivedRequest { get; set; }
        public bool? IsInterested { get; set; }
        public string Contact { get; set; }

        // Address
        public string Address { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }

        // Academic
        public string Institute { get; set; }
        public string Degree { get; set; }
        public string Department { get; set; }
        public int? Year { get; set; }
        public string EnrolYear { get; set; }
        public string Technology { get; set; }

        // Educational Details
        public string EnrollmentNumber { get; set; }
        public string TenthGrade { get; set; }
        public string TwelfthGrade { get; set; }
        public double? FourthSemester { get; set; }
        public double? FifthSemester { get; set; }
        public double? SixthSemester { get; set; }
        public double? SeventhSemester { get; set; }
        public double? EighthSemester { get; set; }
        public string OverallPercentage { get; set; }

        // Professional
        public int? ExperienceInMonths { get; set; }
        public int? Backlog { get; set; }

        // Extra Info
        public DateTime? DOB { get; set; }
        public string Gender { get; set; }
        public string PhotoPath { get; set; }
        public string ResumePath { get; set; }
        public string ResultStatus { get; set; }

        // Status
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
