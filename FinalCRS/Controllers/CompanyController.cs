using FinalCRS.Models;
using CsvHelper.Configuration;
using CsvHelper;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace FinalCRS.Controllers
{
    public class CompanyController : Controller
    {
        private readonly CRSContext cr;
        public CompanyController(CRSContext cr)
        {
            this.cr = cr;
        }

        //[HttpGet]
        //public IActionResult FillForm()
        //{
        //    var form = cr.GoogleForms.OrderByDescending(f => f.Id).FirstOrDefault();
        //    ViewBag.FormLink = form?.FormLink;
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult FillForm(FormResponse model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        cr.FormResponses.Add(model);
        //        cr.SaveChanges();
        //        ViewBag.Message = "Response submitted successfully.";
        //    }

        //    return View(model);
        //}
        //public async Task<IActionResult> Index()
        //{
        //    var url = "https://docs.google.com/spreadsheets/d/e/2PACX-1vQGE3qgO5y1fpIBl3pDObbyZ8MN0GxtTUtMk3ThtmiRZC9PgQCjHe2Dw0uvcmJjXFtYfRbwvIVN3V7R/pub?output=csv";

        //    using var client = new HttpClient();
        //    var csv = await client.GetStringAsync(url);

        //    using var reader = new StringReader(csv);
        //    var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        //    {
        //        HasHeaderRecord = true
        //    };

        //    using var csvReader = new CsvReader(reader, config);
        //    csvReader.Context.RegisterClassMap<FormResponseMap>(); // Explicitly map headers
        //    var records = csvReader.GetRecords<FormResponse>().ToList();

        //    return View(records);
        //}
        public ActionResult ViewFormLinks()
        {
            var forms = cr.RecruitmentForms.Where(f => f.IsVisibleToCompany).ToList();

            if (forms == null || !forms.Any())
            {
                ViewBag.Message = "No form links available.";
            }

            return View(forms);
        }
        public async Task<IActionResult> Index()
        {
            var companies = await cr.CompanyDetails.ToListAsync();
            return View(companies);
        }
        public IActionResult CompanyHrDashboard()
        {
             int? companyId = HttpContext.Session.GetInt32("CompanyId");
            //int? companyId = 1;
            if (companyId == null)
            {
                return RedirectToAction("Login", "Home");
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
        // GET: CompanyDetails/Create
    }
}