using System.Net;
using System.Text;
using FinalCRS.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FinalCRS.Controllers
{
    public class TPOController : Controller
    {
        private readonly CRSContext cr;
        private readonly ILogger<TPOController> logger;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public TPOController(CRSContext cr, ILogger<TPOController> log, IWebHostEnvironment webHostEnvironment)
        {
            this.cr = cr;
            logger = log;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Logout()
        {
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Index2()
        {
            var students = cr.Students.ToList();
            return View(students);
        }
        // TPO sends placement request to all students
        [HttpPost]
        public JsonResult SendPlacementRequest()
        {
            var students = cr.Students.ToList();

            foreach (var student in students)
            {
                student.HasReceivedRequest = true; // Mark request as sent
                student.IsInterested = null; // Reset response for new requests
            }
            cr.SaveChanges();

            return Json(new { success = true, message = "Placement request sent to all students!" });
        }

        // Optional: Fetch all students who have responded
        public ActionResult Responses()
        {
            var respondedStudents = cr.Students.Where(s => s.IsInterested.HasValue).ToList();
            return View(respondedStudents);
        }
        public IActionResult DownloadInterestedStudentsCsv()
        {
            var students = cr.Students.Where(s => s.IsInterested == true).ToList();

            var builder = new StringBuilder();
            builder.AppendLine("Student ID, Name, Email, Resume Link");

            foreach (var student in students)
            {
                builder.AppendLine($"{student.StudentId}, {student.Name}, {student.PersonalEmail}, {student.ResumePath ?? "No Resume"}");
            }

            byte[] byteArray = Encoding.UTF8.GetBytes(builder.ToString());
            return File(byteArray, "text/csv", "InterestedStudents.csv");
        }

        [HttpGet]
        //public IActionResult Dashboard()
        //{
        //    var events = cr.Events.OrderByDescending(e => e.CreatedOn).ToList();
        //    var students = cr.Students.ToList();

        //    var viewModel = new DashboardViewModel
        //    {
        //        Events = events,
        //        Students = students
        //    };

        //    return View(viewModel);
        //}

        [HttpGet]
        public ActionResult AddFormLink()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AddFormLink(string formLink)
        {
            if (!string.IsNullOrEmpty(formLink))
            {
                var recruitmentForm = new RecruitmentForm
                {
                    FormLink = formLink,
                    IsVisibleToCompany = true, // Default visibility
                    SubmissionDate = DateTime.Now
                };

                cr.RecruitmentForms.Add(recruitmentForm);
                cr.SaveChanges();

                TempData["Message"] = "Form link added successfully!";
            }
            else
            {
                TempData["Error"] = "Form link cannot be empty!";
            }

            return RedirectToAction("AddFormLink");
        }

        // Action to View All Forms for TPO
        public ActionResult FormLinks()
        {
            var forms = cr.RecruitmentForms.ToList();
            return View(forms);
        }

        // Action to Toggle Form Visibility
        [HttpPost]
        public ActionResult ToggleVisibility(int id)
        {
            var form = cr.RecruitmentForms.Find(id);
            if (form != null)
            {
                form.IsVisibleToCompany = !form.IsVisibleToCompany;
                cr.SaveChanges();
                TempData["Message"] = $"Form visibility updated: {(form.IsVisibleToCompany ? "Visible to Companies" : "Hidden from Companies")}.";
            }
            else
            {
                TempData["Error"] = "Form not found.";
            }

            return RedirectToAction("FormLinks");
        }
        public async Task<IActionResult> AcceptedStudents(int eventId)
        {
            var acceptedStudents = await cr.EventAssignments
                .Where(ea => ea.EventId == eventId && ea.Status == "Accepted")
                .Include(ea => ea.Student)
                .Include(ea => ea.Event)
                .ToListAsync();

            return View(acceptedStudents);
        }
        [HttpGet]
        public IActionResult RejectStudentList(int eventId)
        {
            var rejectedStudents = cr.EventAssignments
                .Include(ea => ea.Student)
                .Where(ea => ea.EventId == eventId && ea.Status == "Rejected")
                .Select(ea => ea.Student)
                .ToList();

            ViewBag.EventId = eventId;
            return View(rejectedStudents);
        }



        public IActionResult CreatePlacementRequest()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult SubmitFormLink(GoogleForm model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        cr.GoogleForms.Add(model);
        //        cr.SaveChanges();
        //        ViewBag.Message = "Form link submitted successfully.";
        //    }

        //    return View(model);
        //}

        public IActionResult Profile()
        {
            string email = HttpContext.Session.GetString("Username");
            var tpo = cr.TPOs
                        .Include(t => t.User) // 👈 Load related User table
                        .FirstOrDefault(t => t.User.Email == email); // 👈 Compare using User.Email
            if (tpo == null)
                return NotFound("TPO profile not found.");
            return View(tpo);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(TPO updated, IFormFile PhotoFile)
        {
            string sessionEmail = HttpContext.Session.GetString("Username");
            var tpo = cr.TPOs.Include(t => t.User).FirstOrDefault(t => t.User.Email == sessionEmail);
            if (tpo == null) return NotFound();
            // Update allowed fields
            tpo.Name = updated.Name;
            tpo.ContactNo = updated.ContactNo;
            // Handle photo upload
            if (PhotoFile != null && PhotoFile.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(PhotoFile.FileName)}";
                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await PhotoFile.CopyToAsync(stream);
                }
                // Delete previous photo
                if (!string.IsNullOrEmpty(tpo.PhotoPath))
                {
                    var oldPath = Path.Combine(uploads, tpo.PhotoPath);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }
                tpo.PhotoPath = fileName;
            }
            cr.SaveChanges();
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }
        public ActionResult DownloadAndStoreResponses()
        {
            try
            {
                // Google Sheets CSV URL
                string csvUrl = "https://docs.google.com/spreadsheets/d/e/2PACX-1vTXERizFXCMJj2y-sVjkGA-xNNb2dUsbjZD1qws5tWLIrkBLWY3ZCPI1fkBLNyGw1qO8QIo99vJ1HnS/pub?output=csv";

                // Download CSV Data
                WebClient client = new WebClient();
                string csvData = client.DownloadString(csvUrl);

                if (string.IsNullOrWhiteSpace(csvData))
                {
                    throw new Exception("CSV data is empty or unavailable.");
                }

                // Parse CSV Data
                var lines = csvData.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                var responses = new List<GoogleFormResponse>();

                foreach (var line in lines.Skip(1)) // Skip the header row
                {
                    var values = line.Split(',');

                    // Validate the row structure
                    if (values.Length < 14)
                    {
                        Console.WriteLine($"Skipping invalid row: {line}");
                        continue; // Skip rows with missing columns
                    }

                    var response = new GoogleFormResponse
                    {
                        Timestamp = DateTime.TryParse(values[0], out var timestamp) ? timestamp : DateTime.Now,
                        EmailAddress = values[1],
                        CompanyName = values[2],
                        CompanyPersonName = values[3],
                        CompanyEmailAddress = values[4],
                        ContactPhoneNumber = values[5],
                        CompanyAddress = values[6],
                        SpecificJobTitlesorDescriptions = values[7],
                        RequiredSkills = values[8],
                        PositionsRequired = values[9],
                        EducationalQualification = values[10],
                        ExperienceLevel = values[11],
                        NumberOfVacancies = int.TryParse(values[12], out var vacancies) ? vacancies : 0,
                        AdditionalInformation = values[13]
                    };

                    responses.Add(response);
                }

                // Save responses to the database
                cr.GoogleFormResponses.AddRange(responses);
                cr.SaveChanges();

                TempData["Message"] = "Responses downloaded and stored successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error fetching or storing responses: {ex.Message}";
            }

            return RedirectToAction("ViewResponses");
        }

        // Action to View Stored Responses
        public ActionResult ViewResponses()
        {
            try
            {
                var responses = cr.GoogleFormResponses.ToList();
                if (!responses.Any())
                {
                    ViewBag.Message = "No responses found.";
                }

                return View(responses);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Error retrieving responses: {ex.Message}";
                return View(new List<GoogleFormResponse>());
            }
        }

        public IActionResult DownloadCsv()
        {
            try
            {
                var responses = cr.GoogleFormResponses.ToList();
                if (!responses.Any())
                {
                    TempData["Error"] = "No data available for download.";
                    return RedirectToAction("ViewResponses");
                }

                var csvBuilder = new StringBuilder();
                csvBuilder.AppendLine("Timestamp,EmailAddress,CompanyName,CompanyPersonName,CompanyEmailAddress,ContactPhoneNumber,CompanyAddress,SpecificJobTitlesorDescriptions,RequiredSkills,PositionsRequired,EducationalQualification,ExperienceLevel,NumberOfVacancies,AdditionalInformation");

                foreach (var response in responses)
                {
                    csvBuilder.AppendLine($"{response.Timestamp},{response.EmailAddress},{response.CompanyName},{response.CompanyPersonName},{response.CompanyEmailAddress},{response.ContactPhoneNumber},{response.CompanyAddress},{response.SpecificJobTitlesorDescriptions},{response.RequiredSkills},{response.PositionsRequired},{response.EducationalQualification},{response.ExperienceLevel},{response.NumberOfVacancies},{response.AdditionalInformation}");
                }

                byte[] bytes = Encoding.UTF8.GetBytes(csvBuilder.ToString());
                return File(bytes, "text/csv", "GoogleFormResponses.csv");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error generating CSV: {ex.Message}";
                return RedirectToAction("ViewResponses");
            }
        }
        
        public IActionResult SelectCompany(int eventId)
        {
            ViewBag.Companies = cr.CompanyDetails.ToList(); // Fetch list of companies
            ViewBag.EventId = eventId;
            return View();
        }


        // Handle CSV file upload after selecting a company
        [HttpPost]
        public async Task<IActionResult> UploadCsvForCompany(int eventId, int companyId, IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                TempData["ErrorMessage"] = "No file selected!";
                return RedirectToAction("SelectCompany", new { eventId });
            }

            // Define folder path
            var folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "UploadedCSVs");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Create file path
            var filePath = Path.Combine(folderPath, $"{companyId}_{csvFile.FileName}");

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await csvFile.CopyToAsync(stream);
            }

            // Save file details in database
            var fileUpload = new CompanyFileUpload
            {
                CompanyId = companyId,
                FileName = csvFile.FileName,
                FilePath = filePath
            };

            cr.CompanyFileUploads.Add(fileUpload);
            await cr.SaveChangesAsync();

            TempData["SuccessMessage"] = "CSV file sent successfully to Company HR!";
            return RedirectToAction("List", "TPO");
        }

        [HttpGet]
        public IActionResult Create()
        {
            var studentEmails = cr.Students.Select(s => s.PersonalEmail).ToList();

            ViewBag.AllStudents = studentEmails;

            return View();
        }

        [HttpPost]
        public IActionResult Create(Event model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AllStudents = cr.Students.Select(s => s.PersonalEmail).ToList(); // repopulate after error
                return View(model);
            }

            // Save event
            cr.Events.Add(model);
            cr.SaveChanges();

            TempData["Message"] = "Event created successfully!";
            return RedirectToAction("List", "TPO");
        }

        [HttpGet]
        public IActionResult List()
        {
            var events = cr.Events.OrderByDescending(e => e.CreatedOn).ToList();
            return View(events);
        }

        [HttpGet]
        public IActionResult SendToStudents(int id)
        {
            var eventDetails = cr.Events.FirstOrDefault(e => e.EventId == id);
            if (eventDetails == null)
            {
                TempData["ErrorMessage"] = "Event not found!";
                return RedirectToAction("List", "TPO");
            }

            var students = cr.Students.ToList(); // Fetch all students
            var viewModel = new SendEventViewModel
            {
                Event = eventDetails,
                Students = students
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SendToStudents(int eventId, List<int> selectedStudentIds)
        {
            if (selectedStudentIds == null || !selectedStudentIds.Any())
            {
                ModelState.AddModelError("", "No students selected!");
                return View(); // Re-render with the error
            }

            foreach (var studentId in selectedStudentIds)
            {
                var assignment = new EventAssignment
                {
                    EventId = eventId,
                    StudentId = studentId,
                    Status = "Pending"
                };
                cr.EventAssignments.Add(assignment);
            }

            await cr.SaveChangesAsync();
            return RedirectToAction("List");
        }
        public IActionResult DownloadAcceptedStudentsCsv(int eventId)
        {
            // Ensure the event exists
            var eventDetails = cr.Events.FirstOrDefault(e => e.EventId == eventId);
            if (eventDetails == null)
            {
                TempData["ErrorMessage"] = "Event not found!";
                return RedirectToAction("List", "TPO");
            }

            // Retrieve accepted students
            var acceptedStudents = cr.EventAssignments
                .Include(ea => ea.Student)
                .Where(ea => ea.EventId == eventId && ea.Status == "Accepted")
                .Select(ea => ea.Student)
                .ToList();

            if (acceptedStudents.Count == 0)
            {
                TempData["ErrorMessage"] = "No accepted students for this event!";
                return RedirectToAction("List", "CompanyEvents");
            }

            // Build the CSV content
            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("Name,Email,Contact");

            foreach (var student in acceptedStudents)
            {
                csvBuilder.AppendLine($"{student.Name},{student.PersonalEmail},{student.Contact}");
            }

            // Return the file with proper content headers
            var csvContent = Encoding.UTF8.GetBytes(csvBuilder.ToString());
            return File(csvContent, "text/csv", $"AcceptedStudents_Event{eventId}.csv");
        }
        public IActionResult DownloadRejectedStudentsCsv(int eventId)
        {
            var rejectedStudents = cr.EventAssignments
                .Include(ea => ea.Student)
                .Where(ea => ea.EventId == eventId && ea.Status == "Rejected")
                .Select(ea => ea.Student)
                .ToList();

            if (!rejectedStudents.Any())
            {
                TempData["ErrorMessage"] = "No rejected students found for this event!";
                return RedirectToAction("List");
            }

            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("Name,Email,Contact");

            foreach (var student in rejectedStudents)
            {
                csvBuilder.AppendLine($"{student.Name},{student.PersonalEmail},{student.Contact}");
            }

            var bytes = Encoding.UTF8.GetBytes(csvBuilder.ToString());
            return File(bytes, "text/csv", $"RejectedStudents_Event{eventId}.csv");
        }

        public IActionResult CompanyHrDashboard()
        {
            // int? companyId = HttpContext.Session.GetInt32("CompanyId");
            int? companyId = 1;
            if (companyId == null)
            {
                return RedirectToAction("Login");
            }
            var files = cr.CompanyFileUploads
                .Where(f => f.CompanyId == companyId)
                .ToList();

            return View(files);
        }
        public IActionResult DownloadCompanyCsv(int fileId)
        {
            var file = cr.CompanyFileUploads.FirstOrDefault(f => f.Id == fileId);
            if (file == null || !System.IO.File.Exists(file.FilePath))
            {
                TempData["ErrorMessage"] = "File not found!";
                return RedirectToAction("CompanyHrDashboard", new { companyId = file.CompanyId });
            }

            return File(System.IO.File.ReadAllBytes(file.FilePath), "text/csv", file.FileName);
        }
    }
}
