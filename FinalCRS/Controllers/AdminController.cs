using FinalCRS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using FinalCRS.Controllers.Helpers;
using FinalCRS.Models.Helpers;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FinalCRS.Controllers
{
    public class AdminController : Controller
    {
        private readonly CRSContext cr;
        private object totalAdded;

        public AdminController(CRSContext cr)
        {
            this.cr = cr;
        }
        [HttpGet]
        public JsonResult IsEmailAvailable(string email)
        {
            bool exists = cr.Users.Any(u => u.Email == email);
            return Json(!exists); // returns true if email is available
        }
        public IActionResult Profile()
        {
            string email = HttpContext.Session.GetString("Username");

            var admin = cr.Admins
                          .Include(a => a.User)
                          .FirstOrDefault(a => a.User.Email == email);

            return View(admin);
        }

        [HttpPost]
        public IActionResult UpdateProfile(Admin updated)
        {
            string sessionEmail = HttpContext.Session.GetString("Username");
            var admin = cr.Admins
                          .Include(a => a.User)
                          .FirstOrDefault(a => a.User.Email == sessionEmail);
            if (admin == null) return NotFound();
            admin.Name = updated.Name;
            admin.ContactNo = updated.ContactNo;
            cr.SaveChanges();
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Index(string selectedYear)
        {
            var years = cr.Students
                          .Where(s => s.EnrolYear != null)
                          .Select(s => s.EnrolYear)
                          .Distinct()
                          .ToList();

            ViewBag.EnrolYears = new SelectList(years);

            var students = cr.Students
                             .Include(s => s.User)
                             .Where(s => string.IsNullOrEmpty(selectedYear) || s.EnrolYear == selectedYear)
                             .Select(s => new StudentViewModel
                             {
                                 StudentId = s.StudentId,
                                 Email = s.User.Email,
                                 PersonalEmail = s.PersonalEmail,
                                 Name = s.Name,
                                 HasReceivedRequest = s.HasReceivedRequest,
                                 IsInterested = s.IsInterested,
                                 Contact = s.Contact,
                                 Address = s.Address,
                                 City = s.City,
                                 District = s.District,
                                 State = s.State,
                                 Pincode = s.Pincode,
                                 Institute = s.Institute,
                                 Degree = s.Degree,
                                 Department = s.Department,
                                 Year = s.Year,
                                 EnrolYear = s.EnrolYear,
                                 Technology = s.Technology,
                                 EnrollmentNumber = s.EnrollmentNumber,
                                 TenthGrade = s.TenthGrade,
                                 TwelfthGrade = s.TwelfthGrade,
                                 FourthSemester = s.FourthSemester,
                                 FifthSemester = s.FifthSemester,
                                 SixthSemester = s.SixthSemester,
                                 SeventhSemester = s.SeventhSemester,
                                 EighthSemester = s.EighthSemester,
                                 OverallPercentage = s.OverallPercentage,
                                 ExperienceInMonths = s.ExperienceInMonths,
                                 Backlog = s.Backlog,
                                 DOB = s.DOB,
                                 Gender = s.Gender,
                                 PhotoPath = s.PhotoPath,
                                 ResumePath = s.ResumePath,
                                 ResultStatus = s.ResultStatus,
                                 CreatedAt = s.CreatedAt,
                                 UpdatedAt = s.UpdatedAt
                             })
                             .ToList();

            return View(students);
        }
        private string GenerateRandomPassword(int length = 6)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
        public IActionResult BulkInsert()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BulkInsert(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "File upload failed! Please select a valid CSV file.";
                return RedirectToAction("BulkInsert");
            }

            int totalAdded = 0;
            var duplicateEmails = new List<string>();

            var existingEmails = cr.Users.Select(u => u.Email).ToHashSet(StringComparer.OrdinalIgnoreCase);

            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                bool isHeader = true;

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');

                    if (isHeader)
                    {
                        isHeader = false;
                        continue; // skip header
                    }

                    if (values.Length >= 3)
                    {
                        string email = values[0].Trim();
                        string personalEmail = values[1].Trim();
                        string enrolYear = values[2].Trim();

                        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(personalEmail))
                            continue;

                        if (existingEmails.Contains(email))
                        {
                            duplicateEmails.Add(email);
                            continue;
                        }

                        string password = GenerateRandomPassword();
                        var encryptedPassword = PasswordEncryptor.Encrypt(password);

                        var user = new User
                        {
                            Email = email,
                            Password = encryptedPassword,
                            Role = "Student",
                            CreatedAt = DateTime.Now
                        };

                        cr.Users.Add(user);
                        await cr.SaveChangesAsync(); // to get UserId

                        var student = new Student
                        {
                            UserId = user.UserId,
                            Name = "",
                            PersonalEmail = personalEmail,
                            Contact = "",
                            Department = "BMIIT",
                            Year = 1,
                            EnrolYear = enrolYear,
                            Flag = false,
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now
                        };

                        cr.Students.Add(student);
                        totalAdded++;

                        // Send email
                        string subject = "Welcome to Campus Recruitment System - Student Account Created";
                        string body = $@"
Dear Student,

Your account has been successfully created.

🆔 Username: {email}
🔐 Temporary Password: {password}

Please log in and change your password after first login.

Best regards,  
Campus Recruitment System Team";

                        EmailHelper.Send(personalEmail, subject, body);

                        existingEmails.Add(email); // so duplicates in same CSV are not allowed
                    }
                }
            }

            await cr.SaveChangesAsync();

            if (totalAdded > 0)
                TempData["Success"] = $"{totalAdded} student(s) added successfully.";

            if (duplicateEmails.Any())
                TempData["Error"] = "The following email(s) already exist and were skipped: " + string.Join(", ", duplicateEmails);

            return RedirectToAction("BulkInsert");
        }


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> Register(string Name, string Email, string Password, string ContactNo, string Role, string CompanyName, string Address)
        {
            string encryptedPassword = PasswordEncryptor.Encrypt(Password);

            var user = new User
            {
                Email = Email,
                Password = encryptedPassword,
                Role = Role,
                CreatedAt = DateTime.Now
            };

            cr.Users.Add(user);
            await cr.SaveChangesAsync(); // Save to get UserId

            if (Role == "HR")
            {
                var hr = new CompanyDetail
                {
                    UserId = user.UserId,
                    Name = Name,
                    ContactNo = ContactNo,
                    CompanyName = CompanyName,
                    Address = Address
                };

                cr.CompanyDetails.Add(hr);
            }
            else if (Role == "TPO")
            {
                var tpo = new TPO
                {
                    UserId = user.UserId,
                    Name = Name,
                    ContactNo = ContactNo
                };

                cr.TPOs.Add(tpo);
            }

            await cr.SaveChangesAsync();

            string subject = $"Welcome to Campus Recruitment System - {Role} Account Created";
            string body = $@"
Dear {Name},

Your {Role} account has been successfully created.

🆔 Username: {Email}
🔐 Password: {Password}

Please log in and change your password after first use.

Best regards,  
Campus Recruitment System Team";

            EmailHelper.Send(Email, subject, body);
            ViewBag.Message = $"{Role} registered and email sent successfully.";

            return RedirectToAction("Index", "Admin");
        }

    }
}