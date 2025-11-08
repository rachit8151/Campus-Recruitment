using System.Reflection.Metadata;
using System.Xml.Linq;
using FinalCRS.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using static System.Net.Mime.MediaTypeNames;

namespace FinalCRS.Controllers
{
    public class HRController : Controller
    {
        private readonly CRSContext cr;

        public HRController(CRSContext context)
        {
            cr = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Profile()
        {
            string email = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("Login", "Home");
            }
            var hr = cr.CompanyDetails
                       .Include(h => h.User)
                       .FirstOrDefault(h => h.User.Email == email);
            if (hr == null)
            {
                return NotFound("HR profile not found.");
            }
            return View(hr);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(CompanyDetail updated, IFormFile LogoFile)
        {
            string sessionEmail = HttpContext.Session.GetString("Username");
            var company = cr.CompanyDetails
                            .Include(c => c.User)
                            .FirstOrDefault(c => c.User.Email == sessionEmail);

            if (company == null) return NotFound();

            // Update editable fields
            company.Name = updated.Name;
            company.ContactPerson = updated.ContactPerson;
            company.Designation = updated.Designation;
            company.ContactNo = updated.ContactNo;
            company.EmailAddress = updated.EmailAddress;
            company.WebsiteURL = updated.WebsiteURL;
            company.Address = updated.Address;
            company.Industry = updated.Industry;
            company.JobLocation = updated.JobLocation;
            company.JobRole = updated.JobRole;
            company.RequiredDegree = updated.RequiredDegree;
            company.Requirements = updated.Requirements;
            company.Vacancies = updated.Vacancies;
            company.AnnualPackage = updated.AnnualPackage;
            company.BondDurationYears = updated.BondDurationYears;
            company.AdditionalInformation = updated.AdditionalInformation;

            // Handle logo file upload
            if (LogoFile != null && LogoFile.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(LogoFile.FileName)}";
                var filePath = Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await LogoFile.CopyToAsync(stream);
                }

                if (!string.IsNullOrEmpty(company.LogoPath))
                {
                    var oldPath = Path.Combine(folder, company.LogoPath);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                company.LogoPath = fileName;
            }

            await cr.SaveChangesAsync();
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }
        public IActionResult EventList()
        {
            var events = cr.PlacementEvents
                .Include(e => e.Rounds)
                .OrderByDescending(e => e.CreatedDate)
                .ToList();

            return View(events);
        }

        public IActionResult Index1()
        {
            var companies = cr.CompanyDetails
                           .Include(c => c.Students) // Make sure to include Students
                           .ToList();

            return View(companies);
        }
        public IActionResult RoundSummary(int companyId)
        {
            // Load all rounds for the company with related selections and student info
            var rounds = cr.Rounds
                .Include(r => r.StudentRoundSelections)
                    .ThenInclude(srs => srs.Student)
                .Where(r => r.CompanyId == companyId)
                .ToList();

            // Load company name
            var company = cr.CompanyDetails.FirstOrDefault(c => c.CompanyId == companyId);
            ViewBag.CompanyName = company?.Name ?? "Company";

            return View(rounds);
        }


        public IActionResult CreateRound(int companyId)
        {
            var existingRounds = cr.Rounds
                .Where(r => r.CompanyId == companyId)
                .Select(r => r.RoundName)
                .ToList();

            ViewBag.CompanyId = companyId;

            var allRoundTypes = new List<string>
        {
            "Aptitude/Written Test",
            "Technical/Coding Round",
            "HR/Management Interview"
        };

            // Remove already conducted rounds
            var availableRounds = allRoundTypes.Except(existingRounds).ToList();

            if (!availableRounds.Any())
            {
                ViewBag.Message = "All rounds have been created already.";
                return View("AllRoundsCreated");
            }

            ViewBag.RoundOptions = availableRounds;

            var students = cr.Students
                .Where(s => s.IsInterested == true)
                .ToList();

            return View(students);
        }

  


            public IActionResult GenerateStudentPDF(int studentId)
            {
                var student = cr.Students
                    .Include(s => s.StudentRoundSelections)
                        .ThenInclude(srs => srs.Round)
                    .FirstOrDefault(s => s.StudentId == studentId);

                if (student == null)
                {
                    return NotFound("Student not found.");
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    iTextSharp.text.Document doc = new iTextSharp.text.Document();
                    PdfWriter.GetInstance(doc, ms);
                    doc.Open();

                    iTextSharp.text.Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.Black);
                    iTextSharp.text.Font bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 12, BaseColor.DarkGray);

                // Title
                Paragraph title = new Paragraph("Student Report", titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER
                    };
                    doc.Add(title);
                    doc.Add(new Paragraph("\n"));

                    // Student Details
                    doc.Add(new Paragraph($"Name: {student.Name}", bodyFont));
                    doc.Add(new Paragraph($"Email: {student.PersonalEmail}", bodyFont));
                    doc.Add(new Paragraph($"Contact: {student.Contact}", bodyFont));
                    doc.Add(new Paragraph($"Degree: {student.Degree}", bodyFont));
                    doc.Add(new Paragraph($"Department: {student.Department}", bodyFont));
                    doc.Add(new Paragraph("\n"));

                    // Round performance table
                    PdfPTable table = new PdfPTable(3);
                    table.WidthPercentage = 100;
                    table.SetWidths(new float[] { 3, 2, 2 });

                    table.AddCell("Round Name");
                    table.AddCell("Marks");
                    table.AddCell("Status");

                    foreach (var round in student.StudentRoundSelections)
                    {
                        table.AddCell(round.Round.RoundName);
                        table.AddCell(round.Remarks);
                        table.AddCell(round.IsSelected ? "Passed" : "Not Selected");
                    }

                    doc.Add(table);
                    doc.Close();

                    return File(ms.ToArray(), "application/pdf", $"{student.Name}_Report.pdf");
                }
            }



           


    [HttpPost]
        public IActionResult SubmitRound(int companyId, string roundName, List<int> studentIds, List<int> marks)
        {
            // Prevent duplicate round insert
            if (cr.Rounds.Any(r => r.CompanyId == companyId && r.RoundName == roundName))
            {
                TempData["Error"] = "This round has already been created for the company.";
                return RedirectToAction("CreateRound", new { companyId });
            }

            var round = new Round
            {
                CompanyId = companyId,
                RoundName = roundName,
                ScheduledDate = DateTime.Now,
                IsCompleted = true
            };

            cr.Rounds.Add(round);
            cr.SaveChanges();

            for (int i = 0; i < studentIds.Count; i++)
            {
                var selection = new StudentRoundSelection
                {
                    StudentId = studentIds[i],
                    RoundId = round.RoundId,
                    IsSelected = marks[i] > 35,
                    Remarks = $"Marks: {marks[i]}",
                    SelectionDate = DateTime.Now
                };
                cr.StudentRoundSelections.Add(selection);
            }

            cr.SaveChanges();

            return RedirectToAction("RoundComplete");
        }
        public IActionResult StudentReport(int studentId)
        {
            var student = cr.Students
                .Include(s => s.StudentRoundSelections)
                .ThenInclude(srs => srs.Round)
                .FirstOrDefault(s => s.StudentId == studentId);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            var report = new
            {
                StudentName = student.Name,
                Email = student.PersonalEmail,
                Rounds = student.StudentRoundSelections.Select(srs => new
                {
                    RoundName = srs.Round.RoundName,
                    Marks = srs.Remarks,
                    Selected = srs.IsSelected ? "Passed" : "Not Selected",
                    SelectionDate = srs.SelectionDate.ToString("dd-MM-yyyy")
                }).ToList()
            };

            return View(report);
        }

        public IActionResult RoundComplete()
        {
            return View();
        }

    }
}
