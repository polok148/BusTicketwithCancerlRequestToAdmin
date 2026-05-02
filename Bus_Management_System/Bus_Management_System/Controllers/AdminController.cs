using Bus_Management_System.Models;
using Bus_Management_System.Models.AdminViewModel;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using static System.Net.WebRequestMethods;

namespace Bus_Management_System.Controllers
{
    public class AdminController : Controller
    {
        private DBConnection _Context; 

           public AdminController()
        {
            _Context = new DBConnection();
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            
            if (Request.Cookies["Admin_Email"]==null)
            {
                return RedirectToAction("login", "Admin");
            }

            var adminname = _Context.Admins
                .Where(a => a.AdminEmail == Request.Cookies["Admin_Email"])
                .Select(a => new
                {
                   Name = a.AdminName
                }).FirstOrDefault();

            ViewBag.AdminName = adminname?.Name;
            return View();
        }

        //fuction for getting login page
        [HttpGet]
        public IActionResult login()
        {

            if (Request.Cookies["Admin_Email"] != null)
            {
                return RedirectToAction("Dashboard","Admin");
            }

            return View();
        }

        //function for process the login form
        [HttpPost]
        public IActionResult login(AdminViewModel adminViewModel)
        {

            try
            {
                if (ModelState.IsValid)
                {
                    bool is_admin = _Context.Admins
                        .Any(a => a.AdminEmail == adminViewModel.Email
                                         && a.Password == adminViewModel.Password);
                    if (is_admin)
                    {
                        if (adminViewModel.Remember)
                        {
                            var cookioption = new CookieOptions
                            {
                                Expires = DateTime.Now.AddHours(8),
                                Path = "/",
                                Secure = true,
                                HttpOnly = true,
                            };

                            Response.Cookies.Append("Admin_Email", adminViewModel.Email, cookioption);
                        }
                        else
                        {
                            var cookioption = new CookieOptions
                            {

                                Path = "/",
                                Secure = true,
                                HttpOnly = true,
                            };

                            Response.Cookies.Append("Admin_Email", adminViewModel.Email, cookioption);
                        }

                        return RedirectToAction("Dashboard","Admin");

                    }
                    else
                    {
                        ViewBag.InvalidAdmin = "Invalid email or password. Please try again.";
                        return View(adminViewModel);
                    }

                }
            }
            catch (Exception)
            {
              return RedirectToAction("ServerError", "Error");
            }

            return View(adminViewModel);
        }

        //fuction for logout
        public IActionResult logout()
        {
            if (Request.Cookies["Admin_Email"]==null)
            {
               return RedirectToAction("login","Admin");
            }

            Response.Cookies.Delete("Admin_Email");
            TempData["Success"] = "You have successfully logged out.";
            return RedirectToAction("login","Admin");
        }


        //function for display forgatepassword form
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            if (Request.Cookies["Admin_Email"] != null)
            {
                return RedirectToAction("Dashboard","Admin");
            }

            return View();
        }

        //function for send otp to Admin email
        [HttpPost]
        public IActionResult ForgotPassword(ForgatePasswordViewModel viewModel)
        {
            if (Request.Cookies["Admin_Email"] != null)
            {
                return RedirectToAction("Dashboard", "Admin");
            }


            if (!ModelState.IsValid) {

               return View(viewModel);
                
            }

            try
            {
                // send otp
                string otp = RandomNumberGenerator.GetInt32(1000, 9999).ToString();

                var optionconfi = new MimeMessage();

                optionconfi.From.Add(
                    new MailboxAddress("Bus Booking", "shahidulislampolok@gmail.com")
                );

                optionconfi.To.Add(
                    new MailboxAddress(viewModel.Email, viewModel.Email)
                );

                optionconfi.Subject = "Your OTP for Password Reset";

                optionconfi.Body = new TextPart("plain")
                {
                    Text = $"Hello {viewModel.Email},\n\n" +
               $"We received a request to reset your account password.\n\n" +
               $"Your One-Time Password (OTP) is: {otp}\n\n" +
               $"This OTP will expire in 30 sec.\n" +
               $"If you did not request a password reset, please ignore this email.\n\n" +
               $"Thank you"
                };

                using var smtp = new MailKit.Net.Smtp.SmtpClient();

                smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

                // App Password (16 digit)
                smtp.Authenticate("shahidulislampolok@gmail.com", "hmtkiicmnbhsvdgi");

                smtp.Send(optionconfi);
                smtp.Disconnect(true);

                HttpContext.Session.SetString("OTP", otp);
                HttpContext.Session.SetString("Email", viewModel.Email);
                HttpContext.Session.SetString("OTPExpiry", DateTime.Now.AddSeconds(30).ToString());
            }
            catch (Exception)
            {
                return RedirectToAction("ServerError","Error");
            }
          
            return RedirectToAction("EmailVerification","Admin");
        }


        //function for display email verfication page for 
        [HttpGet]
        public IActionResult EmailVerification()
        {

            return View();
           
        }


        //function for verify admin email
        [HttpPost]
        public IActionResult EmailVerification(OtpVarificationViewModel otpVarification)
        {
            if (!ModelState.IsValid) {
                ViewBag.InvalidOtp= "Please provide a valid OTP.";
            }

            DateTime expiryTime = DateTime.Parse(HttpContext.Session.GetString("OTPExpiry"));



            if (DateTime.Now > expiryTime)
            {
                HttpContext.Session.Remove("OTP");
                ViewBag.InvalidOtp = "OTP has expired. Please resend a new one.";

                return View();
            }

            string form_otp = otpVarification.Digit1 + otpVarification.Digit2 + otpVarification.Digit3 + otpVarification.Digit4;

            if (HttpContext.Session.GetString("OTP") == form_otp)
            {
                HttpContext.Session.Remove("OTP");
                return RedirectToAction("ResetPassword","Admin");
            }
            else
            {
                ViewBag.InvalidOtp = "OTP is not correct. Please provide valid OTP";
                return View();
            }

           

        }


       //function to dispaly forgate password page

        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View();
        }

        //function to dispaly forgate password page

        [HttpPost]
        public IActionResult ResetPassword(ResetPasswordViewModel resetPasswordView)
        {
            if (!ModelState.IsValid) {

                return View(resetPasswordView);
            }
            try
            {
                if (HttpContext.Session.GetString("Email") != null)
                {

                    var adminmodel = _Context.Admins.FirstOrDefault(a => a.AdminEmail == HttpContext.Session.GetString("Email"));

                    if (adminmodel != null)
                    {

                        adminmodel.Password = resetPasswordView.Password;

                        _Context.SaveChanges();

                        return RedirectToAction("SuccessResetPassword", "Admin");
                    }
                    else
                    {
                        ViewBag.InvalidOtp = "Invalid email. Please try again.";

                    }

                }
            }
            catch (Exception) {

                return RedirectToAction("ServerError", "Error");
            }


                return View();
            }


        //funcion for showng success message

        public IActionResult SuccessResetPassword()
        {
            return View();
        }





    }
}
