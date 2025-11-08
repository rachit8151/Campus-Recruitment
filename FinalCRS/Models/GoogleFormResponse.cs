using System.ComponentModel.DataAnnotations;

namespace FinalCRS.Models
{
    public class GoogleFormResponse
    {
        [Key]
        public int Id { get; set; }

        // Primary Key
        public DateTime Timestamp { get; set; } // Submission Date and Time
        public string EmailAddress { get; set; } // Submitter's Email
        public string CompanyName { get; set; } // Name of the Company
        public string CompanyPersonName { get; set; } // Contact Person Name
        public string CompanyEmailAddress { get; set; } // Contact Email
        public string ContactPhoneNumber { get; set; } // Contact Number
        public string CompanyAddress { get; set; } // Address of the Company
        public string SpecificJobTitlesorDescriptions { get; set; } // Job Titles/Descriptions
        public string RequiredSkills { get; set; } // Skills Required
        public string PositionsRequired { get; set; } // Positions Required
        public string EducationalQualification { get; set; } // Qualification Needed
        public string ExperienceLevel { get; set; } // Experience Requirements
        public int NumberOfVacancies { get; set; } // Vacancies Available
        public string AdditionalInformation { get; set; }
    }
}
