using FinalCRS.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net;
using FinalCRS.Models;

namespace FinalCRS.Controllers
{
    public class SendEmailrequestController : Controller
    {
        private readonly CRSContext cr;
        public SendEmailrequestController(CRSContext cr)
        {
            this.cr = cr;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult SendEmail()
        {
            var model = new SendEmailViewModel
            {
                Students = cr.Students.ToList(),
                HRs = cr.CompanyDetails.ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult SendEmail(SendEmailViewModel model)
        {
            if (model.SelectedStudentIds == null || model.SelectedStudentIds.Count == 0)
            {
                TempData["Message"] = "Please select at least one student and one HR.";
                return RedirectToAction("SendEmail");
            }

            var selectedStudents = cr.Students.Where(s => model.SelectedStudentIds.Contains(s.StudentId)).ToList();
            //var selectedHr = cr.HRs.FirstOrDefault(h => h.HrId == model.SelectedHrId);

            //if (selectedHr == null)
            //{
            //    TempData["Message"] = "Invalid HR selected.";
            //    return RedirectToAction("SendEmail");
            //}

            foreach (var student in selectedStudents)
            {
                try
                {
                    var smtpClient = new SmtpClient("smtp.gmail.com")
                    {
                        Port = 587,
                        Credentials = new NetworkCredential("rachit1575@gmail.com", "wcuj vgbh yfch rmut"),
                        EnableSsl = true
                    };

                    var mail = new MailMessage
                    {
                        From = new MailAddress("rachit1575@gmail.com"),
                        Subject = model.Subject ?? "Regarding Campus Placement",
                        //Body = model.Body ?? $"Dear {student.Email},\n\nYou have a message from TPO. Check Dashboard",
                        IsBodyHtml = false
                    };

                    mail.To.Add(student.PersonalEmail);
                    smtpClient.Send(mail);
                }
                catch (Exception ex)
                {
                   // Console.WriteLine($"Error sending email to {student.Email}: {ex.Message}");
                }
            }

            TempData["Message"] = "Emails sent successfully!";
            return RedirectToAction("SendEmail");
        }


        public IActionResult SendEmailToHR()
        {
            var model = new SendEmailToHRViewModel
            {
                HRs = cr.CompanyDetails.ToList()
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult SendEmailToHR(SendEmailToHRViewModel model)
        {
            if (model.SelectedHrIds == null || model.SelectedHrIds.Count == 0)
            {
                TempData["Message"] = "Please select at least one HR.";
                return RedirectToAction("SendEmailToHR");
            }

            var selectedHRs = cr.CompanyDetails.Where(h => model.SelectedHrIds.Contains(h.CompanyId)).ToList();

            foreach (var hr in selectedHRs)
            {
                try
                {
                    var smtpClient = new SmtpClient("smtp.gmail.com")
                    {
                        Port = 587,
                        Credentials = new NetworkCredential("rachit1575@gmail.com", "wcuj vgbh yfch rmut"),
                        EnableSsl = true
                    };

                    var mail = new MailMessage
                    {
                        From = new MailAddress("rachit1575@gmail.com", "Campus Recruitment Team"),
                        Subject = model.Subject ?? "Important Message from Admin",
                        Body = model.Body ?? $"Dear {hr.Name},\n\nThis is a message regarding placement coordination.",
                        IsBodyHtml = false
                    };

                    //mail.To.Add(hr.Email);
                    smtpClient.Send(mail);
                }
                catch (Exception ex)
                {
                    //Console.WriteLine($"Failed to send email to {hr.Email}: {ex.Message}");
                }
            }

            TempData["Message"] = "Emails sent to selected HRs!";
            return RedirectToAction("SendEmailToHR");
        }
    }

    }
