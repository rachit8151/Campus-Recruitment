using FinalCRS.Models;

namespace FinalCRS.Models
{
    public class SendEmailToHRViewModel
    {
        public List<int> SelectedHrIds { get; set; }

        public List<CompanyDetail> HRs { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }
    }

}
