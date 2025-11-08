using Microsoft.AspNetCore.Mvc;
using FinalCRS.Models;

namespace FinalCRS.Controllers
{
    public class RequestStudentController : Controller
    {
        private readonly CRSContext _context;
        public RequestStudentController(CRSContext cb)
        {
            this._context = cb;

        }

        // Load student dashboard for logged-in user
        public ActionResult Dashboard()
        {
            string loggedInEmail = HttpContext.Session.GetString("Username");
            var student = _context.Students.FirstOrDefault(s => s.PersonalEmail == loggedInEmail);

            if (student == null)
            {
                return RedirectToAction("Login");
            }

            return View(student);
        }

        // Student responds to placement request
        //[HttpPost]
        //public JsonResult UpdateStudentResponse([FromBody] Student request)
        //{
        //    Console.WriteLine($"Received: {request.StudentId}, Interested: {request.IsInterested}");

        //    var student = _context.Students.FirstOrDefault(s => s.StudentId == request.StudentId);
        //    if (student != null)
        //    {
        //        student.IsInterested = request.IsInterested;
        //        _context.SaveChanges();
        //        return Json(new { success = true, message = "Response recorded!" });
        //    }
        //    return Json(new { success = false, message = "Student not found." });
        //}
        [HttpPost]
        public JsonResult UpdateStudentResponse(int studentId, bool response)
        {
            var student = _context.Students.FirstOrDefault(s => s.StudentId == studentId);
            if (student != null)
            {
                student.IsInterested = response; // Save response
                _context.SaveChanges();

                return Json(new { success = true, message = "Response recorded!", newStatus = response ? "Yes" : "No" });
            }
            return Json(new { success = false, message = "Student not found." });
        }



        // Handle resume upload


        // Upload resume - Only accessible if student responded Yes
        [HttpPost]
        public ActionResult UploadResume(int studentId, IFormFile resume)
        {
            var student = _context.Students.FirstOrDefault(s => s.StudentId == studentId);

            if (student == null || student.IsInterested != true)
            {
                return Json(new { success = false, message = "You must confirm interest before uploading a resume!" });
            }

            if (resume != null && resume.Length > 0)
            {
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Resumes", resume.FileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    resume.CopyTo(stream);
                }

                student.ResumePath = "/Resumes/" + resume.FileName;
                _context.SaveChanges();

                return Json(new { success = true, message = "Resume uploaded successfully!" });
            }

            return Json(new { success = false, message = "Resume upload failed. Please try again." });
        }
    }
}
