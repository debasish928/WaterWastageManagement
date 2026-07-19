
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaterWastageManagement.Models;
using WaterWastageManagement.Services;

namespace WaterWastageManagement.Controllers
{
    public class UserController : Controller
    {
        ProjectContext _db;
        IWebHostEnvironment _env;
        PasswordSecurityService _pservice;
        IEmailService _emailService;
        public UserController(ProjectContext db, IWebHostEnvironment env, PasswordSecurityService pservice, IEmailService emailService)
        {
            _db = db;
            _env = env;
            _pservice = pservice;
            _emailService = emailService;
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(User obj)
        {
            var email = (obj.Email ?? string.Empty).Trim();
            var password = (obj.Password ?? string.Empty).Trim();
            obj.Email = email;
            obj.Password = password;

            var admincheck = await _db.TblAdmin.Where(a => a.Email == email && a.Password == password).FirstOrDefaultAsync();
            if (admincheck != null)
            {
                HttpContext.Session.SetString("AdminEmail", email);
                return RedirectToAction("AdminDashBoard", "Admin");
            }

            var pendingOtpEmail = HttpContext.Session.GetString("PendingOtpEmail");
            var pendingOtpCode = HttpContext.Session.GetString("PendingOtpCode");

            if (!string.IsNullOrWhiteSpace(obj.OtpCode))
            {
                var enteredOtp = obj.OtpCode.Trim();
                if (pendingOtpEmail == email && string.Equals(pendingOtpCode, enteredOtp, StringComparison.OrdinalIgnoreCase))
                {
                    HttpContext.Session.Remove("PendingOtpEmail");
                    HttpContext.Session.Remove("PendingOtpCode");
                    HttpContext.Session.SetString("UserEmail", email);
                    return RedirectToAction("Welcome");
                }

                ViewBag.Message = "Invalid OTP code. Please try again.";
                ViewBag.ShowOtpVerification = true;
                return View(obj);
            }

            var result = await _db.TblUser.Where(a => a.Email == email).FirstOrDefaultAsync();
            if (result == null)
            {
                ViewBag.Message = "Invalid Email";
                return View(obj);
            }

            bool loginsuccess = _pservice.VerifyPassword(password, result.Password);
            if (loginsuccess)
            {
                var otpCode = GenerateOtpCode();
                try
                {
                    await _emailService.SendWelcomeEmailAsync(result.Email, $"{result.FirstName} {result.LastName}".Trim(), otpCode);
                    HttpContext.Session.SetString("PendingOtpEmail", email);
                    HttpContext.Session.SetString("PendingOtpCode", otpCode);
                    ViewBag.Message = "A verification code has been sent to your email. Enter it to continue.";
                }
                catch (Exception ex)
                {
                    HttpContext.Session.SetString("PendingOtpEmail", email);
                    HttpContext.Session.SetString("PendingOtpCode", otpCode);
                    ViewBag.Message = "A verification code could not be delivered. Please try again later.";
                }

                ViewBag.ShowOtpVerification = true;
                return View(obj);
            }

            ViewBag.Message = "Invalid Password";
            return View(obj);
        }

        private static string GenerateOtpCode()
        {
            return Random.Shared.Next(100000, 999999).ToString();
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            string User_email = Convert.ToString(HttpContext.Session.GetString("UserEmail"));
            if (!string.IsNullOrEmpty(User_email))
            {
                var result = await _db.TblUser.Where(a => a.Email == User_email).FirstOrDefaultAsync();
                return View(result);
            }
            else
            {
                TempData["Message"] = "You Have To Login First";
                return RedirectToAction("Login");
            }
        }
        [HttpGet]
        public IActionResult Forget()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Forget(User obj)
        {
            try
            {
                // 1. Validate if the user exists with matching security criteria
                var result = await _db.TblUser.Where(a => a.Email == obj.Email
                    && a.SecurityQuestion == obj.SecurityQuestion
                    && a.Answer == obj.Answer).FirstOrDefaultAsync();

                if (result != null)
                {
                    // 2. Double check if a new password has been passed from our popup step
                    string newPassword = Request.Form["NewPassword"];
                    if (!string.IsNullOrEmpty(newPassword))
                    {
                        // Hash and securely update the password fields
                        result.Password = _pservice.HashPassword(newPassword.Trim());
                        await _db.SaveChangesAsync();

                        TempData["Message"] = "Password Reset Successfully!";
                        return RedirectToAction("Login");
                    }

                    // 3. If first validation passed but no password provided yet, re-render with trigger state
                    ViewBag.OpenPasswordModal = true;

                    // Retain the posted variables so our modal form knows who to update
                    return View(obj);
                }
                else
                {
                    ViewBag.Message = "Wrong Email or Security Question and Answer credentials.";
                    return View(obj);
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"An error occurred: {ex.Message}";
                return View(obj);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditProfile(User obj)
        {
            try
            {
                string userEmail = Convert.ToString(HttpContext.Session.GetString("UserEmail"));
                if (string.IsNullOrEmpty(userEmail))
                {
                    TempData["Message"] = "You Have To Login First";
                    return RedirectToAction("Login");
                }

                var existingUser = await _db.TblUser.FirstOrDefaultAsync(u => u.Email == (string.IsNullOrWhiteSpace(obj.Email) ? userEmail : obj.Email));
                if (existingUser == null)
                {
                    TempData["Message"] = "User not found.";
                    return RedirectToAction("Login");
                }

                var oldPic = existingUser.ProfilePicName;
                if (obj.ProfilePicFile != null)
                {
                    existingUser.ProfilePicName = UploadImage(obj.ProfilePicFile);
                    string picpath = Path.Combine(_env.WebRootPath, "Picture", oldPic);
                    if (!string.IsNullOrWhiteSpace(oldPic) && System.IO.File.Exists(picpath))
                    {
                        System.IO.File.Delete(picpath);
                    }
                }

                existingUser.FirstName = obj.FirstName;
                existingUser.LastName = obj.LastName;
                existingUser.PhoneNumber = obj.PhoneNumber;
                existingUser.Address = obj.Address;
                existingUser.City = obj.City;
                existingUser.State = obj.State;
                existingUser.Pincode = obj.Pincode;
                existingUser.Gender = obj.Gender;
                existingUser.SecurityQuestion = obj.SecurityQuestion;
                existingUser.Answer = obj.Answer;
                existingUser.FamilyMembersCount = obj.FamilyMembersCount;

                await _db.SaveChangesAsync();
                TempData["Message"] = "Updated Successfully";
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Updated Failure";
            }
            return RedirectToAction("Welcome");
        }
        public async Task<IActionResult> Welcome()
        {
            string User_email = Convert.ToString(HttpContext.Session.GetString("UserEmail"));
            if (!string.IsNullOrEmpty(User_email))
            {
                var result = await _db.TblUser.Where(a => a.Email == User_email).FirstOrDefaultAsync();
                if (result == null)
                {
                    TempData["Message"] = "User not found.";
                    return RedirectToAction("Login");
                }

                var userPropertyIds = await _db.Property
                    .Where(p => p.Email == User_email && p.PropertyId.HasValue)
                    .Select(p => p.PropertyId!.Value)
                    .ToListAsync();

                var meterIds = await _db.TblSmartMeters
                    .Where(m => userPropertyIds.Contains(m.PropertyId ?? 0))
                    .Select(m => m.MeterId)
                    .ToListAsync();

                var userLogs = await _db.WaterConsumptionLog
                    .Include(l => l.SmartMeter)
                    .Where(l => meterIds.Contains(l.MeterId))
                    .OrderByDescending(l => l.Timestamp)
                    .ToListAsync();

                ViewBag.WaterConsumptionLogs = userLogs;
                return View(result);
            }
            else
            {
                TempData["Message"] = "You Have To Login First";
                return RedirectToAction("Login");
            }
        }
        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignIn(User obj)
        {
            try
            {
                if (obj.ProfilePicFile != null)
                {
                    obj.ProfilePicName = UploadImage(obj.ProfilePicFile);

                }
                obj.Password = _pservice.HashPassword(obj.Password.Trim());
                await _db.TblUser.AddAsync(obj);
                await _db.SaveChangesAsync();
                TempData["Message"] = "SignIn Succcessfully";
            }
            catch (Exception ex)
            {
                TempData["Message"] = "SignIn Faliur";
            }
            return RedirectToAction("Login");
        }
        public string UploadImage(IFormFile picFile)
        {
            string folderPath = Path.Combine(_env.WebRootPath, "Picture");

            // Creates the folder if it doesn't exist.
            // Does nothing if it already exists.
            Directory.CreateDirectory(folderPath);

            string picName = $"{Guid.NewGuid():N}_{Path.GetFileName(picFile.FileName)}";

            string filePath = Path.Combine(folderPath, picName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                picFile.CopyTo(fileStream);
            }

            return picName;
        }


    }
}
