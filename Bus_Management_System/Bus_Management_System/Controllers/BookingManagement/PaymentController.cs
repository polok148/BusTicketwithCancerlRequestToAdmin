using Bus_Management_System.Models;
using Bus_Management_System.Models.TicketsBookingViewModel;
using Bus_Management_System.OtpServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
//using System.Linq;
//using System.Net;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers.BookingManagement
{
    public class PaymentController : Controller
    {
        private DBConnection _connection;
       private EmailService _sendingEmailService;
        public PaymentController() { 
         _connection= new DBConnection();
           _sendingEmailService= new EmailService();
        }


        public IActionResult GetAllPayment(int? page)
        {
            var paymentmodel = _connection.Payments
                       .Include(p => p.Booking)
                       .ThenInclude(p => p.User)
                       .Select(p => new PaymentViewModel
                       {
                           TransactionId=p.TransactionId,
                           issuedByUser=p.Booking.User.FullName,
                           Phone=p.Booking.User.UserPhone,
                          
                           TotalAmount=p.Booking.TotalAmount,
                           paymentMethod=p.PaymentMethod,
                           Status=p.Booking.Status,
                           RefundStatus=p.RefundStatus ?? "",
                           RefundDate=p.RefundDate
                       }).ToList();

            var pageNumber = page ?? 1;
            var pageSize = 5;
            var items = paymentmodel;
            var pagedList = items.ToPagedList(pageNumber, pageSize);

            return View(pagedList);
        }


        [HttpGet]
        public IActionResult Refund(string tnx)
        {

            if (string.IsNullOrWhiteSpace(tnx))
            {
                return RedirectToAction("GetAllPayment", "Payment");
            }

           

            var refundViewModel = _connection.Payments
                        .Where(p=>p.TransactionId==tnx)
                      .Include(p => p.Booking)
                      .ThenInclude(p => p.User)
                      .Select(p => new RefundViewModel
                      {
                          TransactionId = p.TransactionId,
                          issuedByUser = p.Booking.User.FullName,
                          Phone = p.Booking.User.UserPhone,
                          Email = p.Booking.User.UserEmail,
                          OriginalAmount = p.Booking.TotalAmount,
                          paymentMethod = p.PaymentMethod,
                          RefundAmount=p.Booking.TotalAmount,
                          RefundStatus = p.RefundStatus 
                        
                      }).FirstOrDefault();

            if (refundViewModel == null)
            {
                return RedirectToAction("GetAllPayment","Payment");
            }

            if (refundViewModel.RefundStatus!="pending")
            {
                return RedirectToAction("GetAllPayment", "Payment");
            }
          
            return View(refundViewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refund(RefundViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var payment = _connection.Payments
                .Include(p => p.Booking)
                .FirstOrDefault(p => p.TransactionId == model.TransactionId);

            if (payment == null)
            {
                TempData["Error"] = "Payment not found.";
                return RedirectToAction("GetAllPayment");
            }

            if (payment.RefundStatus == "refunded")
            {
                TempData["Error"] = "Already refunded!";
                return RedirectToAction("GetAllPayment");
            }

            if (string.IsNullOrEmpty(payment.BankTranId))
            {
                TempData["Error"] = "Bank Transaction ID not found.";
                return RedirectToAction("GetAllPayment");
            }

            try
            {
                string storeId = "easyt69ea00df6be16";
                string storePassword = "easyt69ea00df6be16@ssl";

                string refundRefId = "REF_" + Guid.NewGuid().ToString("N")[..10];

                // ✅ WORKING SANDBOX ENDPOINT (IMPORTANT)
                string url = "https://sandbox.sslcommerz.com/validator/api/merchantTransIDvalidationAPI.php" +
                    "?bank_tran_id=" + payment.BankTranId +
                    "&store_id=" + storeId +
                    "&store_passwd=" + storePassword +
                    "&refund_amount=" + payment.Booking.TotalAmount.ToString("F2") +
                    "&refund_remarks=" + Uri.EscapeDataString("User Cancelled Booking") +
                    "&format=json";

                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(40);

                string responseRaw = await client.GetStringAsync(url);

                // 🔍 Debug
                Console.WriteLine("=== SSL RESPONSE ===");
                Console.WriteLine(responseRaw);
                Console.WriteLine("====================");

                if (string.IsNullOrWhiteSpace(responseRaw))
                {
                    TempData["Error"] = "Empty response from SSLCommerz";
                    return RedirectToAction("GetAllPayment");
                }

                JObject result = JObject.Parse(responseRaw);

                string apiConnect = result["APIConnect"]?.ToString();
                string status = result["status"]?.ToString()?.ToLower();

                // ✅ STRICT CHECK
                if (apiConnect == "DONE" && status == "success")
                {
                    payment.RefundStatus = "refunded";
                    payment.RefundDate = DateTime.Now;

                    payment.Booking.Status = "cancelled";

                    _connection.SaveChanges();

                    //await _sendingEmailService.SendRefundNotification(
                    // payment.Booking.User.UserEmail,
                    // payment.TransactionId,
                    //  payment.Booking.TotalAmount
                    //  );

                    TempData["Success"] = "Refund successful!";
                }
                else
                {
                    string reason =
                        result["failedreason"]?.ToString() ??
                        result["errorReason"]?.ToString() ??
                        result["message"]?.ToString() ??
                        responseRaw;

                    TempData["Error"] = "Refund failed: " + reason;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Exception: " + ex.Message;
            }

            return RedirectToAction("GetAllPayment");
        }






        //[HttpPost]
        //public async Task<IActionResult> Refund(RefundViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }


        //    var payment = _connection.Payments
        //        .Include(p => p.Booking)
        //        .ThenInclude(b => b.User)
        //        .FirstOrDefault(p => p.TransactionId == model.TransactionId);

        //    if (payment == null)
        //        return RedirectToAction("GetAllPayment");

        //    if (string.IsNullOrEmpty(payment.BankTranId))
        //    {
        //        TempData["Error"] = "Bank Transaction ID not found. Refund not possible.";
        //        return RedirectToAction("GetAllPayment");
        //    }

        //    string url = "https://sandbox.sslcommerz.com/validator/api/merchantTransIDvalidationAPI.php" +
        //        "?bank_tran_id=" + payment.BankTranId +
        //        "&store_id=" + "your_store" +
        //        "&store_passwd=" + "your_pass" +
        //        "&refund_amount=" + payment.Booking.TotalAmount +
        //        "&refund_remarks=" + Uri.EscapeDataString("User Cancelled") +
        //        "&format=json";

        //    string response;

        //    using (var client = new HttpClient())
        //    {
        //        response = await client.GetStringAsync(url);
        //    }

        //    // ✅ JSON Parse
        //    var result = Newtonsoft.Json.Linq.JObject.Parse(response);
        //    string status = result["status"]?.ToString();

        //    if (status == "success")
        //    {
        //        payment.RefundStatus = "refunded";
        //        payment.RefundDate = DateTime.Now;

        //        _connection.SaveChanges();

        //        TempData["Success"] = "Refund completed successfully!";
        //    }
        //    else
        //    {
        //        TempData["Error"] = "Refund failed!";
        //    }

        //    return RedirectToAction("GetAllPayment");
        //}

    }
}
