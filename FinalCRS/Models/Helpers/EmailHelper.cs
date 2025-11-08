using System.Net.Mail;
using System.Net;

namespace FinalCRS.Models.Helpers
{
    public class EmailHelper
    {
        public static void Send(string toEmail, string subject, string body)
        {
            var fromAddress = new MailAddress("rachit1575@gmail.com", "Campus Recruitment System");
            var toAddress = new MailAddress(toEmail);
            const string fromPassword = "wcuj vgbh yfch rmut"; // App password or SMTP password

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com", // Change if you're using another provider
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }
        }
    }
}
