using FinalCRS.Models;

namespace FinalCRS.Controllers
{
    public class SendEmailViewModel
    {

        public List<int> SelectedStudentIds { get; set; }
        public int SelectedHrId { get; set; }

        public List<Student> Students { get; set; }
        public List<CompanyDetail> HRs { get; set; }

        public string Subject { get; set; }
        public string Body { get; set; }
      
    }
}