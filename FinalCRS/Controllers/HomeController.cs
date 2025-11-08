using System.Diagnostics;
using FinalCRS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using FinalCRS.Controllers.Helpers;
using FinalCRS.Models.Helpers;

namespace FinalCRS.Controllers
{
    public class HomeController : Controller
    {
        private readonly CRSContext cr;
        private readonly IMemoryCache imc;
        public HomeController(CRSContext c, IMemoryCache imc)
        {
            this.cr = c;
            this.imc = imc;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Login login)
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }

            string userKey = $"LoginAttempts_{login.Username}";
            string lockoutKey = $"Lockout_{login.Username}";

            // Check lockout
            if (imc.TryGetValue(lockoutKey, out DateTime lockoutTime))
            {
                if (DateTime.Now < lockoutTime)
                {
                    ViewBag.Message = $"Account is locked. Try again at {lockoutTime:HH:mm:ss}.";
                    return View(login);
                }
                else
                {
                    imc.Remove(lockoutKey);
                    imc.Remove(userKey);
                }
            }

            string encryptedPassword = PasswordEncryptor.Encrypt(login.Password);

            // Get user from Users table
            var user = cr.Users.FirstOrDefault(u => u.Email == login.Username && u.Password == encryptedPassword);

            if (user == null)
            {
                int attempts = imc.GetOrCreate(userKey, entry =>
                {
                    entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                    return 0;
                });

                attempts++;

                if (attempts >= 3)
                {
                    imc.Set(lockoutKey, DateTime.Now.AddMinutes(3));
                    imc.Remove(userKey);
                    ViewBag.Message = "Too many failed attempts. Try again after 3 minutes.";
                }
                else
                {
                    imc.Set(userKey, attempts);
                    ViewBag.Message = $"Invalid credentials. Attempt {attempts} of 3.";
                }
                return View(login);
            }

            // Handle student-specific Flag (change password required)
            if (user.Role == "Student")
            {
                var student = cr.Students.FirstOrDefault(s => s.UserId == user.UserId);
                if (student != null && !student.Flag)
                {
                    HttpContext.Session.SetString("TempUserEmail", login.Username);
                    return RedirectToAction("ChangePassword", "Student");
                }
            }
            // Set session
            imc.Remove(userKey);
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("Username", user.Email);
            HttpContext.Session.SetInt32("UserId", user.UserId);
            //  HttpContext.Session.SetInt32("StudentId", loggedInStudent.Id);
            if (user.Role == "Student")
            {
                var loggedInStudent = cr.Students.FirstOrDefault(s => s.UserId == user.UserId);
                if (loggedInStudent != null)
                {
                    HttpContext.Session.SetInt32("StudentId", loggedInStudent.StudentId);
                }
            }
            // Redirect based on role
            return user.Role switch
            {
                "Admin" => RedirectToAction("Index", "Admin"),
                "Student" => RedirectToAction("Index", "Student"),
                "HR" => RedirectToAction("Index", "HR"),
                "TPO" => RedirectToAction("Index", "TPO"),
                _ => View(login) // fallback, if role is invalid
            };
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Home");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ForgetPassword(ForgotPassword model)
        {
            if (string.IsNullOrEmpty(model.Email))
            {
                ModelState.AddModelError("", "Email is required.");
                return View(model);
            }

            var user = cr.Users.FirstOrDefault(x => x.Email == model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "No account found with this email.");
                return View(model);
            }

            // Generate OTP
            string otp = new Random().Next(100000, 999999).ToString();
            HttpContext.Session.SetString("ResetOTP", otp);
            HttpContext.Session.SetString("ResetEmail", user.Email);
            HttpContext.Session.SetString("ResetRole", user.Role);

            // Send email
            EmailHelper.Send(user.Email, "Password Reset OTP", $"Your OTP is {otp}");

            return RedirectToAction("VerifyOtp");
        }

        [HttpGet]
        public IActionResult VerifyOtp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult VerifyOtp(VerifyOtp model)
        {
            var storedOtp = HttpContext.Session.GetString("ResetOTP");
            if (storedOtp == model.OTP)
            {
                return RedirectToAction("ResetPassword");
            }

            ModelState.AddModelError("", "Invalid OTP");
            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ResetPassword(ResetPassword model)
        {
            if (model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View(model);
            }

            string email = HttpContext.Session.GetString("ResetEmail");
            string role = HttpContext.Session.GetString("ResetRole");

            var user = cr.Users.FirstOrDefault(u => u.Email == email && u.Role == role);
            if (user != null)
            {
                user.Password = PasswordEncryptor.Encrypt(model.NewPassword);

                // Optional: If it's a student, set Flag to true
                if (role == "Student")
                {
                    var student = cr.Students.FirstOrDefault(s => s.UserId == user.UserId);
                    if (student != null)
                    {
                        student.Flag = true;
                    }
                }

                cr.SaveChanges();
                TempData["Success"] = "Password reset successful. You can now log in.";
                return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Something went wrong. Please try again.");
            return View(model);
        }
    }
}
