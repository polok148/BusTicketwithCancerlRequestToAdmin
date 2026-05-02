using Bus_Management_System.Models;
using Bus_Management_System.Models.EastTripManagementViewModel;
using Bus_Management_System.OtpServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace Bus_Management_System.Controllers.EasyTripBDlManagement
{
    public class AccountController : Controller
    {

        private DBConnection _context;

        private readonly EmailService emailService;

        public AccountController() { 
            _context = new DBConnection();
           emailService = new EmailService();
        }


        //user login or not checkng

        private bool IsUserLoggedIn()
        {
           return !string.IsNullOrEmpty(Request.Cookies["userEmail"]);
        }



            [HttpGet]
        public IActionResult Register()
        {
            if(IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }


      


        //function for send otp to user to create account
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {

            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }


            if (!ModelState.IsValid)
            {
                return View(registerViewModel);
            }



            HttpContext.Session.SetString("Email", registerViewModel.Email);
            HttpContext.Session.SetString("UserData", JsonConvert.SerializeObject(registerViewModel));

            HttpContext.Session.SetString("OTPExpiry",
           DateTimeOffset.UtcNow.AddMinutes(5).ToString("o"));



            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserEmail == registerViewModel.Email || u.UserPhone == registerViewModel.Mobile);
            if (existingUser != null)
            {
                TempData["ErrorMessage"] = "Email or phone number is already registered. Please log in or use a different email and phone number.";

                return RedirectToAction("Register");
            }


            var isBlocked = await _context.IpOtpLogs.AnyAsync(o => o.Email == registerViewModel.Email && o.Status == "blocked" && o.BlockedUntil > DateTime.UtcNow);
            if (isBlocked)
            {
                return RedirectToAction("OtpVerification");
               
            }


            
        var otp = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

            var existingOtpLog = await _context.IpOtpLogs.FirstOrDefaultAsync(o => o.Email == registerViewModel.Email);
            if (existingOtpLog != null)
            {
                existingOtpLog.OtpCode = otp;
                existingOtpLog.ExpireAt = DateTime.UtcNow.AddMinutes(5);
                existingOtpLog.AttemptCount = 0;
                existingOtpLog.CreatedAt = DateTime.UtcNow;
                existingOtpLog.Status = "active";
                existingOtpLog.IsUsed=false;

                await _context.SaveChangesAsync();
                await emailService.SendOtp(registerViewModel.Email, otp);
                return RedirectToAction("OtpVerification");
            }

            var otpmodel= new IpOtpLog
            {
                Email = registerViewModel.Email,
                OtpCode = otp,
                ExpireAt = DateTime.UtcNow.AddMinutes(5),
                AttemptCount = 0,
                IsUsed = false,
                CreatedAt= DateTime.UtcNow,
                Status= "active"


            };

      
            _context.IpOtpLogs.Add(otpmodel);
              await _context.SaveChangesAsync();

          await emailService.SendOtp(registerViewModel.Email, otp);

           
            return RedirectToAction("OtpVerification","Account");
        
        }


        // ================= OTP PAGE =================
         [HttpGet]
            public IActionResult OtpVerification()
            {

            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }


            var email = HttpContext.Session.GetString("Email");

            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "An error occurred while processing your registration. Please try again.";
                return RedirectToAction("Register");
            }

            var otpLog = _context.IpOtpLogs.FirstOrDefault(o => o.Email == email && o.Status == "blocked");
            if (otpLog != null && otpLog.Status == "blocked" && otpLog.BlockedUntil > DateTime.UtcNow)
            {
                ViewBag.ErrorMessage = "Too many attempts.You are blocked for 1 hour. Try later.";
                ViewBag.Email = email;
                ViewBag.isBlocked = true;
               

                return View();
            }

                ViewBag.Email = HttpContext.Session.GetString("Email");
            ViewBag.ErrorMessage = TempData["ErrorMessage"];
              ViewBag.Email = email;

            var expiryString = HttpContext.Session.GetString("OTPExpiry");

            SetRemainingTime(expiryString);

            return View();
            }

        // ================= OTP VERIFY =================
     
            [HttpPost]
            public async Task<IActionResult> OtpVerification(VerifyOtpViewModel model)
            {

            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }

            var expiryString = HttpContext.Session.GetString("OTPExpiry");

            if (!ModelState.IsValid)
                {
                    ViewBag.Email = HttpContext.Session.GetString("Email");
                  
                   SetRemainingTime(expiryString);
                    return View(model);
                }


                var email = HttpContext.Session.GetString("Email");

           

            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "An error occurred while processing your registration. Please try again.";
                return RedirectToAction("Register");
            }



            var otpLog = await _context.IpOtpLogs.FirstOrDefaultAsync(o => o.Email == email && o.IsUsed == false);


            if (otpLog == null) {

                TempData["ErrorMessage"] = "An error occurred while processing your registration. Please try again.";
                return RedirectToAction("Register");
            }


              if(otpLog.Status == "blocked" && otpLog.BlockedUntil > DateTime.UtcNow)
              {
                TempData["ErrorMessage"] = "You are blocked for 1 hour. Try later.";
                TempData["Email"] = HttpContext.Session.GetString("Email");
                TempData["isBlocked"] = "yes";
                SetRemainingTime(expiryString);
                return RedirectToAction("OtpVerification");
              }



                if (otpLog.ExpireAt < DateTime.UtcNow)
              {
                TempData["ErrorMessage"] = "OTP expired. Please request a new one.";
                TempData["Email"] = HttpContext.Session.GetString("Email");
                
                SetRemainingTime(expiryString);
                return RedirectToAction("OtpVerification");
            }



            if (model.FullOtp?.Trim() != otpLog.OtpCode)
                   {
                      otpLog.AttemptCount++;
                await _context.SaveChangesAsync();

                if (otpLog.AttemptCount >= 4)
                   {
                    otpLog.BlockedUntil = DateTime.UtcNow.AddHours(1);
                    otpLog.Status = "blocked";
                    await _context.SaveChangesAsync();
                    TempData["ErrorMessage"] = "Too many attempts. You are blocked for 1 hour.";
                    TempData["Email"] = HttpContext.Session.GetString("Email");

                  

                   
                    SetRemainingTime(expiryString);
                    TempData["isBlocked"] = true;
                    return RedirectToAction("OtpVerification");
                }
               
                   
                TempData["ErrorMessage"] = "Invalid OTP. Please try again.";
                TempData["Email"] = HttpContext.Session.GetString("Email");

              

                
                SetRemainingTime(expiryString);

                return RedirectToAction("OtpVerification");
            }


              otpLog.IsUsed = true;
            

            var userDataJson = HttpContext.Session.GetString("UserData");

                if (string.IsNullOrEmpty(userDataJson))
                    return RedirectToAction("Register");

                var registerModel =
                    JsonConvert.DeserializeObject<RegisterViewModel>(userDataJson);


            if (registerModel == null)
            {
                TempData["ErrorMessage"] = "An error occurred while processing your registration. Please try again.";
                return RedirectToAction("Register");
            }



            var user = new User
                {
                    UserEmail = registerModel.Email,
                    FullName = registerModel.FirstName + " " + registerModel.LastName,
                    UserPhone = registerModel.Mobile,
                    Password = BCrypt.Net.BCrypt.HashPassword(registerModel.Password)
                };

                _context.Users.Add(user);
             await _context.SaveChangesAsync();

                HttpContext.Session.Remove("UserData");
             HttpContext.Session.Remove("Email");
                HttpContext.Session.Remove("OTPExpiry");
             

            TempData["SuccessMessage"] = "Account created successfully!";
                return RedirectToAction("Login");
            }



     
        [HttpPost]
        public async Task<IActionResult> ResendOtp()
        {

            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }


            var email = HttpContext.Session.GetString("Email");

            if (string.IsNullOrEmpty(email))
            {
                TempData["ErrorMessage"] = "An error occurred while processing your request. Please try again.";
                return RedirectToAction("Register");
            }


            // NEW OTP GENERATE
            var otp = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

            var otpLog = await _context.IpOtpLogs.FirstOrDefaultAsync(o => o.Email == email);

            if (otpLog == null)
            {
                TempData["ErrorMessage"] = "An error occurred while processing your request. Please try again.";
                return RedirectToAction("Register");
            }


            if(otpLog.AttemptCount>=4)
             {
                otpLog.BlockedUntil = DateTime.UtcNow.AddHours(1);
                otpLog.Status = "blocked";
                await _context.SaveChangesAsync();
                TempData["ErrorMessage"] = "Too many attempts. You are blocked for 1 hour.";
                TempData["Email"] = HttpContext.Session.GetString("Email");

                var expiryString = HttpContext.Session.GetString("OTPExpiry");

               

                SetRemainingTime(expiryString);
                TempData["isBlocked"] = true;
                return RedirectToAction("OtpVerification");
            }




            if (otpLog != null) { 
            
                if (otpLog.Status == "blocked" && otpLog.BlockedUntil > DateTime.UtcNow)
                {
                    TempData["ErrorMessage"] = "You are blocked for 1 hour. Try later.";
                    TempData["Email"] = HttpContext.Session.GetString("Email");
                    var expiryString = HttpContext.Session.GetString("OTPExpiry");

                  

                     SetRemainingTime(expiryString);
                    TempData["isBlocked"] = true;
                    return RedirectToAction("OtpVerification");
                }

                otpLog.OtpCode = otp;
                otpLog.AttemptCount++;
                otpLog.IsUsed = false;
                otpLog.CreatedAt = DateTime.UtcNow;
                otpLog.ExpireAt = DateTime.UtcNow.AddMinutes(5);
                otpLog.Status = "active";
                await _context.SaveChangesAsync();

            }


          HttpContext.Session.SetString("OTPExpiry",
                DateTimeOffset.UtcNow.AddMinutes(5).ToString("o"));

               
            await emailService.SendOtp(email, otp);
            TempData["Email"] = email;

            TempData["SuccessMessage"] = "New OTP sent successfully!";
            return RedirectToAction("OtpVerification");
        }




     
        private void SetRemainingTime(string? otpExpiry)
        {
           

          //  var expiryString = HttpContext.Session.GetString("OTPExpiry");
          var expiryString = otpExpiry;

            if (!string.IsNullOrEmpty(expiryString))
            {
                var expiry = DateTimeOffset.Parse(expiryString);
                var remaining = expiry - DateTimeOffset.UtcNow;

                ViewBag.RemainingSeconds =
                    remaining.TotalSeconds > 0 ? (int)remaining.TotalSeconds : 0;
            }
            else
            {
                ViewBag.RemainingSeconds = 0;
            }
        }



        //function to show login page

        [HttpGet]
        public IActionResult Login()
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }


        //function to handle login form submission
        [HttpPost]
        public IActionResult Login(LoginViewModel loginViewModel)
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }


            if (!ModelState.IsValid)
            {
                return View(loginViewModel);
            }

            var user = _context.Users.FirstOrDefault(u => u.UserEmail == loginViewModel.userEmail);

            if (user == null || string.IsNullOrEmpty(user.Password))
            {
                ViewBag.ErrorMessage = "Invalid email or password.";
                return View(loginViewModel);
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(loginViewModel.Password, user.Password);

            if (isValid)
            {
                var cookieOptions = new CookieOptions
                {
                   
                    Path = "/",
                    Secure = true,
                    HttpOnly = true
                };

                if (loginViewModel.RememberMe)
                {
                    cookieOptions.Expires = DateTime.UtcNow.AddDays(7);
                }

                Response.Cookies.Append("userEmail", user.UserEmail, cookieOptions);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.ErrorMessage = "Invalid email or password.";
            return View(loginViewModel);
         


        }



        [HttpGet]
      public IActionResult Logout()
        {
            Response.Cookies.Delete("userEmail");
            TempData["SuccessMessage"] = "Logged out successfully!";
            return RedirectToAction("Login");
        }





        [HttpGet]
        public IActionResult ForgotPassword()
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }


            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel forgotPasswordView)
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }

            if(!ModelState.IsValid)
            {
                return View(forgotPasswordView);
            }
             var user = _context.Users.FirstOrDefault(u => u.UserEmail == forgotPasswordView.Email);

            if(user == null)
            {
                TempData["Error"]= "No account found with that email.";
                return RedirectToAction("ForgotPassword");
            }

            var otp = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

              await emailService.SendOtp(user.UserEmail,otp);

            HttpContext.Session.SetString("resetPassword-Otp",otp);
            HttpContext.Session.SetString("resetPassword-Email", user.UserEmail);
          

            HttpContext.Session.SetString("ResetPassword-OTPExpiry",
          DateTimeOffset.UtcNow.AddMinutes(1).ToString("o"));
            
            return RedirectToAction("EmailVerification");
        }


        [HttpGet]
        public IActionResult EmailVerification()
        {
                if (IsUserLoggedIn())
                {
                    return RedirectToAction("Index", "Home");
                }
    
                var email = HttpContext.Session.GetString("resetPassword-Email");

             
                if (string.IsNullOrEmpty(email))
                {
                    TempData["ErrorMessage"] = "An error occurred while processing your request. Please try again.";
                    return RedirectToAction("ForgotPassword");
                }

            var expiryString = HttpContext.Session.GetString("ResetPassword-OTPExpiry");

            if (string.IsNullOrEmpty(expiryString))
            {
                return RedirectToAction("ForgotPassword");
            }

            SetRemainingTime(expiryString);

            ViewBag.Email = email;
            return View();

        }


        [HttpPost]

        public IActionResult EmailVerification(VerifyOtpViewModel model)
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
         
            if (!ModelState.IsValid)
            {
                ViewBag.Email = HttpContext.Session.GetString("resetPassword-Email");
              
                return View(model);
            }


            var email = HttpContext.Session.GetString("resetPassword-Email");
            var sessionOtp = HttpContext.Session.GetString("resetPassword-Otp");
            var otpExpiryString = HttpContext.Session.GetString("ResetPassword-OTPExpiry");

            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("ForgotPassword");
            }

            if (string.IsNullOrEmpty(otpExpiryString))
            {
                return RedirectToAction("ForgotPassword");
            }


            DateTimeOffset otpExpiry = DateTimeOffset.Parse(otpExpiryString);

            if (DateTimeOffset.UtcNow>otpExpiry)
            {
                TempData["ErrorMessage"] = "OTP expired. Please request a new one.";
                return RedirectToAction("EmailVerification","Account");
            }


            if (sessionOtp!=model.FullOtp)
            {
                TempData["ErrorMessage"] = "Invalid OTP. Please try again.";
                return RedirectToAction("EmailVerification");
            }


            HttpContext.Session.Remove("resetPassword-Otp");
            HttpContext.Session.Remove("ResetPassword-OTPExpiry");

            return RedirectToAction("ResetPassword");
        }


        [HttpGet]

         public IActionResult ResetPassword(){

            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }

                var email = HttpContext.Session.GetString("resetPassword-Email");
                if (string.IsNullOrEmpty(email))
                {
                    return RedirectToAction("ForgotPassword");
                }
               

            return View();
            }



        [HttpPost]

        public async Task<IActionResult> ResetPassword(ResentPasswordViewModel passwordViewModel)
        {
            if (IsUserLoggedIn()){ 
                
                    return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(passwordViewModel);
            }

              var email = HttpContext.Session.GetString("resetPassword-Email");

               if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("ForgotPassword");
            }

             var user = _context.Users.FirstOrDefault(u => u.UserEmail == email);

            if (user == null)
            {
                return RedirectToAction("ForgotPassword");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(passwordViewModel.Password);
              await _context.SaveChangesAsync();
                HttpContext.Session.Remove("resetPassword-Email");
                TempData["SuccessMessage"] = "Password reset successfully! Please log in with your new password.";

            return RedirectToAction("Login");
        }


        //function tro resend otp for forgot password
        [HttpPost]

        public IActionResult resendPasswordOtp()
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
             return RedirectToAction("ForgotPassword");

        }

    }
}
