using FinalCRS.Controllers.Helpers;
using FinalCRS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text;

namespace FinalCRS.Controllers
{
    public class StudentController : Controller
    {
        private readonly CRSContext cr;
        public StudentController(CRSContext cr)
        {
            this.cr = cr;
        }

        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }
        public IActionResult ChangePassword()
        {
            var email = HttpContext.Session.GetString("TempUserEmail");
            if (email == null)
            {
                return RedirectToAction("Login", "Home");
            }

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string newPassword)
        {
            var email = HttpContext.Session.GetString("TempUserEmail");
            if (email == null)
            {
                return RedirectToAction("Login", "Home");
            }

            // Fetch user from Users table
            var user = cr.Users.FirstOrDefault(u => u.Email == email && u.Role == "Student");
            if (user == null)
            {
                ViewBag.Error = "User not found.";
                return View();
            }

            user.Password = PasswordEncryptor.Encrypt(newPassword);

            // Update Flag in Student table
            var student = cr.Students.FirstOrDefault(s => s.UserId == user.UserId);
            if (student != null)
            {
                student.Flag = true;
            }

            await cr.SaveChangesAsync();

            // Clear temp session
            HttpContext.Session.Remove("TempUserEmail");

            TempData["Success"] = "Password changed successfully. Please login again.";
            return RedirectToAction("Login", "Home");
        }

        [HttpGet]
        public IActionResult Profile()
        {
            string email = HttpContext.Session.GetString("Username");
            var student = cr.Students
                            .Include(s => s.User)
                            .FirstOrDefault(s => s.User.Email == email);
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(Student updated, IFormFile PhotoFile)
        {
            string sessionEmail = HttpContext.Session.GetString("Username");
            var student = cr.Students
                            .Include(s => s.User)
                            .FirstOrDefault(s => s.User.Email == sessionEmail);

            if (student == null) return NotFound();

            if (PhotoFile != null && PhotoFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(PhotoFile.FileName)}";
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await PhotoFile.CopyToAsync(stream);
                }

                if (!string.IsNullOrEmpty(student.PhotoPath))
                {
                    var oldPath = Path.Combine(folder, student.PhotoPath);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                student.PhotoPath = fileName;
            }

            // Update profile fields
            student.Name = updated.Name;
            student.Department = updated.Department;
            student.Degree = updated.Degree;
            student.Address = updated.Address;
            student.City = updated.City;
            student.Pincode = updated.Pincode;
            student.District = updated.District;
            student.State = updated.State;
            student.Contact = updated.Contact;
            student.DOB = updated.DOB;
            student.Gender = updated.Gender;

            // New Fields
            student.EnrollmentNumber = updated.EnrollmentNumber;
            student.TenthGrade = updated.TenthGrade;
            student.TwelfthGrade = updated.TwelfthGrade;
            student.FourthSemester = updated.FourthSemester;
            student.FifthSemester = updated.FifthSemester;
            student.SixthSemester = updated.SixthSemester;
            student.SeventhSemester = updated.SeventhSemester;
            student.EighthSemester = updated.EighthSemester;
            student.OverallPercentage = updated.OverallPercentage;
            student.ExperienceInMonths = updated.ExperienceInMonths;
            student.Backlog = updated.Backlog;
            student.Technology = updated.Technology;

            student.UpdatedAt = DateTime.Now;

            await cr.SaveChangesAsync();

            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }
        public ActionResult Index()
        {
            string loggedInEmail = HttpContext.Session.GetString("Username");
            var student = cr.Students.FirstOrDefault(s => s.PersonalEmail == loggedInEmail);

            if (student == null)
            {
                return RedirectToAction("Login", "Home");
            }

            return View(student);
        }
        [HttpPost]
        public JsonResult UpdateStudentResponse(int studentId, bool response)
        {
            var student = cr.Students.FirstOrDefault(s => s.StudentId == studentId);
            if (student != null)
            {
                student.IsInterested = response; // Save response
                cr.SaveChanges();

                return Json(new { success = true, message = "Response recorded!", newStatus = response ? "Yes" : "No" });
            }
            return Json(new { success = false, message = "Student not found." });
        }
        public async Task<IActionResult> Dashboard()
        {
            var studentId = HttpContext.Session.GetInt32("StudentId");
            //if (studentId == null)
            //    return RedirectToAction("Login"); // or handle error

           // var studentId = 3;
            if (studentId == null)
                return RedirectToAction("Login","Home"); // Or show error message

            var assignments = await cr.EventAssignments
                .Include(e => e.Event)
                .Where(e => e.StudentId == studentId)
                .ToListAsync();

            return View(assignments);
        }
        public IActionResult Dashboardevent()
        {
            // Get logged-in student ID (You may use session or User.Identity)
             int userId = int.Parse(HttpContext.Session.GetString("UserId")); // Assuming session-based login
           // int userId = 1;
            var student = cr.Students.FirstOrDefault(s => s.UserId == userId);

            if (student == null)
                return NotFound("Student not found.");

            var selections = cr.StudentRoundSelections
                .Include(s => s.Round)
                    .ThenInclude(r => r.Company)
                .Where(s => s.StudentId == student.StudentId)
                .ToList();

            ViewBag.StudentName = student.Name;
            return View(selections);
        }


        // Handles the Select Students functionality
    


        [HttpPost]
        public async Task<IActionResult> RespondToEvent(int assignmentId, string response)
        {
            var assignment = await cr.EventAssignments.FindAsync(assignmentId);
            if (assignment == null) return NotFound();

            assignment.Status = response; // "Accepted" or "Rejected"
            await cr.SaveChangesAsync();

            return RedirectToAction("Dashboard"); // Student dashboard action
        }

    }
}