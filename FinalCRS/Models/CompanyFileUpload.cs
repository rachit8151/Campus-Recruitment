using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace FinalCRS.Models
{
    public class CompanyFileUpload
    {
        public int Id { get; set; }
        public int CompanyId { get; set; } // Associate file with a company
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public DateTime UploadedOn { get; set; } = DateTime.Now;

        // Navigation Property
        public CompanyDetail Company { get; set; }
    }
}
