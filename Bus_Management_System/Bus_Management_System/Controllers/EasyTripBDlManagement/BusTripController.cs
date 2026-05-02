
using Bus_Management_System.Models;
using Bus_Management_System.Models.EastTripManagementViewModel;
using Bus_Management_System.OtpServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Bus_Management_System.Controllers.EasyTripBDlManagement
{
    public class BusTripController : Controller
    {
        private DBConnection _context;

        private EmailService _sendingPdf;
       
        public BusTripController()
        {

            _context = new DBConnection();
            _sendingPdf = new EmailService();
          
        }


        public bool IsLognedIn()
        {
            
             return string.IsNullOrEmpty(Request.Cookies["userEmail"]);
            
        }




        [HttpGet]
        public IActionResult SearchResult(string from, string to, DateOnly travelDate)
        {

            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }

           
           
            // ⭐ Recent Search Cookie Save
            List<RecentSearchViewModel> searches = new List<RecentSearchViewModel>();

            var cookie = Request.Cookies["RecentSearch"];

            if (!string.IsNullOrEmpty(cookie))
            {
                searches = System.Text.Json.JsonSerializer.Deserialize<List<RecentSearchViewModel>>(cookie)
                     ?? new List<RecentSearchViewModel>();
            }


            searches.RemoveAll(x =>
      x.From == from &&
      x.To == to &&
      x.TravelDate == travelDate);

           

            searches.Insert(0, new RecentSearchViewModel
            {
                From = from,
                To = to,
                TravelDate = travelDate
            });

            searches = searches.Take(4).ToList();

            Response.Cookies.Append(
                "RecentSearch",
                System.Text.Json.JsonSerializer.Serialize(searches),
                new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(3)
                });






            var now = DateTime.Now;
            var today = DateOnly.FromDateTime(now);
            // var cutoffTime = now.TimeOfDay.Add(TimeSpan.FromMinutes(20));
            var cutoffTime = now.AddMinutes(20).TimeOfDay;


            var fromCity = _context.Cities
                       .FirstOrDefault(c => c.CityName == from);

            var toCity = _context.Cities
                            .FirstOrDefault(c => c.CityName == to);
            int fromId = fromCity?.CityId ?? 0;
            int toId = toCity?.CityId ?? 0;

            var route = _context.Routes.Where(r =>
                 r.SourceCityId == fromId &&
                  r.DestinationCityId == toId)
                .Select(route => new
                {
                    routeId = route.RouteId,
                })
              .FirstOrDefault();

            if (route == null)
            {
                return RedirectToAction("BusNotFound");
            }

            var cityList = _context.Cities
                .Select(c => new City
                {

                    CityName = c.CityName
                })
                .ToList();




            var searchResult = _context.Trips
                .Where(t => t.RouteId == route.routeId)
                .Where(t => t.TravelDate == travelDate)
                .Where(t =>
        t.TravelDate > today ||
        (t.TravelDate == today && t.DepartureTime > cutoffTime))
                .Include(t => t.Bus)
                .ThenInclude(b => b.Company)
                .Include(t => t.Route)
                    .ThenInclude(r => r.SourceCity)
                .Include(t => t.Route)
                    .ThenInclude(r => r.DestinationCity)
                 .Select(t => new TripSearchResultViewModel
                 {
                     TripId = t.TripId,
                     TravelDate = t.TravelDate,
                     DepartureTime = t.DepartureTime,
                     ArrivalTime = t.ArrivalTime,


                     FareAmount = t.FareAmount,
                     AvailableSeat = t.AvailableSeat,

                     BusId = t.Bus.BusId,
                     BusNumber = t.Bus.BusNumber,
                     BusType = t.Bus.Type,
                     BusName = t.Bus.Company.CompanyName,

                     RouteId = t.RouteId,
                     SourceCity = t.Route.SourceCity.CityName,
                     DestinationCity = t.Route.DestinationCity.CityName,

                     Cities = cityList
                 })
                 .OrderBy(t => t.DepartureTime)
                 .ToList();

            ViewBag.FromCity = from;
            ViewBag.ToCity = to;
            ViewBag.TravelDate = travelDate;

            if (searchResult.Count == 0)
            {
                return RedirectToAction("BusNotFound");
            }

            return View(searchResult);
        }





        public IActionResult GetTripPoints(int tripId)
        {

            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if(!_context.Trips.Any(t => t.TripId == tripId))
            {
                return Json(new { success = false, title = "Not Found", message = "The specified trip was not found." });
            }

            var points = _context.TripBoardingPoints
     .Where(tb => tb.TripId == tripId)
     .Include(tb => tb.BoardingPoint)
     .Select(tb => new
     {
         StopPointName = tb.BoardingPoint.BoardingPointName,
         stopTime = DateTime.Today.Add(tb.BoardingTime).ToString("hh:mm tt"),
         Type = tb.Type,
         travelDate = tb.Trip.TravelDate.ToString("ddd, dd MMM")
     })
     .ToList();

            return Json(points);
        }




        [HttpGet]
        public IActionResult GetSeats(int busId, int tripId)
        {

            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if(!_context.Trips.Any(t => t.TripId == tripId && t.BusId == busId))
            {
                return Json(new { success = false, title = "Trip Not Found", message = "The specified trip was not found."});
            }


            var userId = _context.Users.Where(u => u.UserEmail == Request.Cookies["userEmail"])
               .Select(u => u.UserId)
               .FirstOrDefault();

            if (userId == 0)
            {
                return Json(new { success = false, title = "Not Found", message = "User not found", redirectUrl = Url.Action("Login", "Account") });
            }


            var expireduserseats = _context.TripSeats
    .Where(x => x.TripId == tripId
             && x.IsHeld
             && x.HoldTime <= DateTime.Now.AddMinutes(-5))
    .ToList();

            if (expireduserseats.Any())
            {
                _context.TripSeats.RemoveRange(expireduserseats);
                _context.SaveChanges();
            }


             var seats = _context.Seats
            .Where(s => s.BusId == busId)
            .ToList();


            var tripSeats = _context.TripSeats
           .Where(ts => ts.TripId == tripId)
           .ToList();


            var tripinf = _context.Trips
                .Where(t => t.TripId == tripId && t.BusId == busId)
                .Include(t => t.Bus)
                .Include(t => t.Route)
                .ThenInclude(r => r.SourceCity)
                .Include(t => t.Route)
                .ThenInclude(r => r.DestinationCity)
                .Select(t => new
                {
                    BusName = t.Bus.Company.CompanyName,
                    BusNumber = t.Bus.BusNumber,
                    BusType = t.Bus.Type,
                    SourceCity = t.Route.SourceCity.CityName,
                    DestinationCity = t.Route.DestinationCity.CityName,
                    TravelDate = t.TravelDate.ToString("ddd, dd MMM"),
                    DepartureTime = DateTime.Today.Add(t.DepartureTime).ToString("hh:mm tt"),
                    ArrivalTime = DateTime.Today.Add(t.ArrivalTime).ToString("hh:mm tt")
                }).FirstOrDefault();






            var bookingseatId = _context.Bookings
     .Where(b => b.TripId == tripId && b.Status == "confirmed")
     .Join(_context.BookingSeats,
           b => b.BookingId,
           bs => bs.BookingId,
           (b, bs) => bs.SeatId)
     .ToList();


           

            var result = new
            {
               
                Trip = tripinf,

                Seats = seats.Select(s =>
                {
                    var tripSeat = tripSeats
                        .FirstOrDefault(x => x.SeatId == s.SeatId && x.TripId == tripId);

                    return new
                    {
                        seatId = s.SeatId,
                        seatName = s.SeatName,
                        IsBooked = bookingseatId.Contains(s.SeatId),
                        userId = userId,
                        IsHeld = tripSeat != null
                                  && tripSeat.IsHeld
                                  && tripSeat.HoldTime > DateTime.Now.AddMinutes(-5),
                        IsMySeat = tripSeat != null
                            && tripSeat.HoldByUserId == userId
                            && tripSeat.HoldTime > DateTime.Now.AddMinutes(-5)

                    };
                })

              
            };




            return Json(result);

        }



       [HttpGet]
        public IActionResult BusNotFound()
        {
            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            return View();

        }



        [HttpPost]
        public IActionResult HoldSeat([FromBody] HoldSeatRequest request)
        {

            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }


            var tripId = request.TripId;
            var seatId = request.SeatId;
            var userId = request.UserId;

         
            var seat = _context.TripSeats
                .FirstOrDefault(x => x.TripId == tripId && x.SeatId == seatId);


          
            if (seat != null && seat.IsHeld && seat.HoldTime > DateTime.Now.AddMinutes(-5))
            {
             
                if (seat.HoldByUserId != request.UserId)
                {
                    return Json(new { success = false,
                   message = "Your seat reservation has expired due to inactivity. Please select the seat again." });
                    }

                   
                    seat.HoldTime = DateTime.Now;
                    _context.SaveChanges();

                    return Json(new { success = true });
                }

           
            if (seat == null)
            {
                seat = new TripSeat
                {
                    TripId = request.TripId,
                    SeatId = request.SeatId,
                    HoldByUserId = request.UserId,
                    IsHeld = true,
                    HoldTime = DateTime.Now
                };
                _context.TripSeats.Add(seat);
            }
            else
            {
                seat.HoldByUserId = request.UserId;
                seat.IsHeld = true;
                seat.HoldTime = DateTime.Now;
            }

            _context.SaveChanges();

            return Json(new { success = true });


        
        }



        [HttpPost]
        public IActionResult ReleaseSeat([FromBody] HoldSeatRequest request)
        {

            if (IsLognedIn())
            {
                return Json(new {success=false,redirectUrl = Url.Action("Login", "Account") });
            }



            var userId = _context.Users.Where(u => u.UserEmail == Request.Cookies["userEmail"])
               .Select(u => u.UserId)
               .FirstOrDefault();

            


            var seat = _context.TripSeats
                .Where(x => x.TripId == request.TripId
                                  && x.SeatId == request.SeatId
                                  && x.HoldByUserId == userId)
                                  .ToList();
               

            if (seat != null && seat.Count>0)
            {
               
                _context.TripSeats.RemoveRange(seat);

                _context.SaveChanges();
            }

            return Json(new { success = true });
        }





        [HttpPost]
        public IActionResult Info([FromBody] PassengerTripInfoViewModel passengerTripInfoView)
        {


            if (IsLognedIn())
            {

                return Json(new {redirectUrl = Url.Action("Login", "Account") });
            }



            if (passengerTripInfoView == null || passengerTripInfoView.TripId == 0)
            {
                return Json(new
                {
                    success = false,
                    title = "Invalid Data",
                    message = "Trip or seat not found"
                });
            }

           

            if (passengerTripInfoView.Seats == null || passengerTripInfoView.Seats.Count == 0)
            {
                return Json(new { success = false, title = "No Seats Selected", message = "Please select at least one seat to proceed." });
            }

            if (passengerTripInfoView.Seats.Count > 4) { 
                 
                return Json(new { success = false, title = "Seat Limit Exceeded", message = "You can select a maximum of 4 seats. Please reduce your selection and try again." });
            }



            var userId= _context.Users.Where(u => u.UserEmail == Request.Cookies["userEmail"])
               .Select(u => u.UserId)
               .FirstOrDefault();

            if (userId == 0)
            {
                return Json(new {redirectUrl = Url.Action("Login", "Account") });
            }





            foreach (var seat in passengerTripInfoView.Seats)
            {
                var tripseat = _context.TripSeats.FirstOrDefault(t => t.TripId == passengerTripInfoView.TripId && t.SeatId == seat.SeatId);

                //if seat not found, return error
                if (tripseat == null)
                {
                    return Json(new { success = false, title = "Seat Not Found", message = "The selected seat is no longer available. Please refresh and try again." });
                }

                //  expired
                if (tripseat.HoldTime <= DateTime.Now.AddMinutes(-5))
                {
                    _context.TripSeats.Remove(tripseat);
                    _context.SaveChanges();

                    return Json(new { success = false,title="Expired", message = "Your seat reservation has expired due to inactivity. Please select the seat again." });
                }

                if (tripseat.HoldByUserId != userId)
                {
                    return Json(new { success = false, title = "Seat Unavailable", message = "The seat has already been reserved by another passenger. Please choose a different seat." });
                }

                
            }

            var expiryTime = DateTime.Now.AddMinutes(5);

            HttpContext.Session.SetString("BookingData", 
                JsonConvert.SerializeObject(passengerTripInfoView));


            HttpContext.Session.SetString(
              "sessionExpired",
             expiryTime.ToString("o"));



            return Json(new { 
                success = true,
                 redirectUrl = Url.Action("Info", "BusTrip")
            });
        }



     






        //passenger trip info page  
       // [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [HttpGet]
        public IActionResult Info()
        {


            //Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
            //Response.Headers["Pragma"] = "no-cache";
            //Response.Headers["Expires"] = "0";


            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }


            var user = _context.Users.Where(u => u.UserEmail == Request.Cookies["userEmail"])
               .Select(u => new User
               {
                    UserId=u.UserId,
                     UserEmail = u.UserEmail,
                     FullName= u.FullName,
                     UserPhone = u.UserPhone 
               })
               .FirstOrDefault();


            if (user == null) {
                return RedirectToAction("Login", "Account");
            }



            var bookingDataJson = HttpContext.Session.GetString("BookingData");
            if (string.IsNullOrEmpty(bookingDataJson))
            {
                return RedirectToAction("Index","Home");
            }

           

            var bookingData = JsonConvert.DeserializeObject<PassengerTripInfoViewModel>(bookingDataJson);

            if (bookingData == null || bookingData.Seats.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }




      var tripBoardingPoint = _context.Trips
                .Where(tb => tb.TripId == bookingData.TripId)
                .Include(tb => tb.TripBoardingPoint)
                .ThenInclude(t => t.BoardingPoint)
                .Select(tb => new TripInfoViewModel
                {
                      TripBoardingPoints = tb.TripBoardingPoint
                      .Where(tp => tp.Type == 1)
                        .Select(tp => new TripBoardingPointViewModel
                        {
                            StopPointName = tp.BoardingPoint.BoardingPointName,
                            StopTime = DateTime.Today.Add(tp.BoardingTime).ToString("hh:mm tt"),
                           
                        })
                          .ToList()
                   })
                .FirstOrDefault();


            if (tripBoardingPoint == null) {
                tripBoardingPoint = new TripInfoViewModel();
               tripBoardingPoint.TripBoardingPoints = new List<TripBoardingPointViewModel>();
            }

            var tripInfo = _context.Trips
                  .Where(t => t.TripId == bookingData.TripId)
                  .Include(t => t.Bus)
                    .Include(t => t.Route)
                    .ThenInclude(r => r.SourceCity)
                    .Include(t => t.Route)
                    .ThenInclude(r => r.DestinationCity)
                    .Select(t => new TripInfoViewModel
                    {
                        TripId = t.TripId,
                        BusName = t.Bus.Company.CompanyName,
                        BusNumber = t.Bus.BusNumber,
                        BusType = t.Bus.Type,
                        SourceCity = t.Route.SourceCity.CityName,
                        DestinationCity = t.Route.DestinationCity.CityName,
                        TravelDate = t.TravelDate.ToString("ddd, dd MMM"),
                        DepartureTime = DateTime.Today.Add(t.DepartureTime).ToString("hh:mm tt"),
                        ArrivalTime = DateTime.Today.Add(t.ArrivalTime).ToString("hh:mm tt"),
                        PassengerTripInfoViewModel = bookingData,
                        TripBoardingPoints =tripBoardingPoint.TripBoardingPoints,
                        userEmail = user.UserEmail,
                        fullName = user.FullName,
                        userPhone = user.UserPhone,
                        fareAmount = t.FareAmount * (bookingData.Seats.Count)
                    })
                  .FirstOrDefault();

            if (tripInfo == null)
            {
                return RedirectToAction("BusNotFound");
            }


            var expireTimeStr = HttpContext.Session.GetString("sessionExpired");

            if (string.IsNullOrEmpty(expireTimeStr) ||
       DateTime.Parse(expireTimeStr) <= DateTime.Now)
            {
                return RedirectToAction("Index","Home");
            }


            DateTime expireTime = DateTime.Parse(expireTimeStr);


            ViewBag.ExpireTime = new DateTimeOffset(expireTime).ToUnixTimeMilliseconds();

          

            return View(tripInfo);

        }



        [HttpPost]
        public async Task<IActionResult> ProceedToPayment(TripInfoViewModel tripInfoView)
        {

           


            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill all the information correctly and ensure all required fields are valid.";
                return RedirectToAction("Info");
            }

            // Get user info
            var user = _context.Users
                .Where(u => u.UserEmail == Request.Cookies["userEmail"])
                .FirstOrDefault();

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get trip info
            var trip = _context.Trips
                .Include(t => t.Route)
                .Include(t => t.Bus)
                .Where(t => t.TripId == tripInfoView.TripId)
                .Select(t => new
                {
                    t.TripId,
                    t.FareAmount,
                })
                .FirstOrDefault();

            if (trip == null)
            {
                TempData["Error"] = "Trip not found.";
                return RedirectToAction("Info");
            }

            var bookingDataJson = HttpContext.Session.GetString("BookingData");
            if (string.IsNullOrEmpty(bookingDataJson))
            {
                return RedirectToAction("Index", "Home");
            }

            var bookingSession = JsonConvert.DeserializeObject<PassengerTripInfoViewModel>(bookingDataJson);

        
            if (bookingSession == null || bookingSession.Seats.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            // Generate unique transaction ID
            string transactionId = "TXN" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(100, 999);
       
            // Store booking data in session
            var pendingBookingData = new PendingBooking
            {
               
                TripId = tripInfoView.TripId,
                UserId = user.UserId,
                passengerFullName = tripInfoView.fullName,
                passengerEmail = tripInfoView.userEmail,
                passengerPhone = tripInfoView.userPhone,
                passengerBoardingPoint = tripInfoView.SelectedBoardingPoint,
                TotalSeat=bookingSession.Seats.Count,
                Status ="pending",
                BookingDate = DateTime.Now,
                totalAmount =(int)trip.FareAmount * (bookingSession.Seats.Count),
                TransactionId= transactionId,
                CreatedAt = DateTime.Now,
                ExpiredAt= DateTime.Now.AddMinutes(10),


            };


            List<PandingBookingSeat> pandingBookingSeats=new List<PandingBookingSeat>();

            foreach (var singleSeat in bookingSession.Seats)
            {
                var seat = new PandingBookingSeat
                {
                    TransactionId=transactionId,
                    SeatId=singleSeat.SeatId,
                    SeatName=singleSeat.SeatName
                };
                pandingBookingSeats.Add(seat);
            }

            _context.PendingBookings.Add(pendingBookingData);
            _context.pendingBookingSeats.AddRange(pandingBookingSeats);
            _context.SaveChanges();


            HttpContext.Session.Remove("BookingData");
            HttpContext.Session.Remove("sessionExpired");

            // Generate SSLCommerz payment (AWAIT HERE)
            return await GenerateSSLCommerzForm(tripInfoView, transactionId, user);
        }




        private async Task<IActionResult> GenerateSSLCommerzForm(TripInfoViewModel model, string transactionId, User user)
        {

           

            // SSLCommerz credentials
            string storeId = "easyt69ea00df6be16";
            string storePassword = "easyt69ea00df6be16@ssl";
            string gatewayUrl = "https://sandbox.sslcommerz.com/gwprocess/v4/api.php";

            // Calculate total amount
            var totalAmount = _context.PendingBookings
                .Where(pb=>pb.TransactionId==transactionId 
                && pb.TripId==model.TripId)
                .Select(pb=>pb.totalAmount)
                 .FirstOrDefault();
               
               
          

            // Prepare post data
            var postData = new Dictionary<string, string>
            {
                ["store_id"] = storeId,
                ["store_passwd"] = storePassword,
                ["total_amount"] = totalAmount.ToString("F2"),
                ["currency"] = "BDT",
                ["tran_id"] = transactionId,
                ["success_url"] = $"{Request.Scheme}://{Request.Host}/BusTrip/ProcessToBooking",
                ["fail_url"] = $"{Request.Scheme}://{Request.Host}/BusTrip/PaymentFail",
                ["cancel_url"] = $"{Request.Scheme}://{Request.Host}/BusTrip/PaymentCancel",
                ["ipn_url"] = $"{Request.Scheme}://{Request.Host}/BusTrip/IPN",
                ["cus_name"] = model.fullName,
                ["cus_email"] = model.userEmail,
                ["cus_phone"] = model.userPhone,
                ["cus_add1"] = "N/A",
                ["cus_city"] = "N/A",
                ["cus_country"] = "Bangladesh",
                ["shipping_method"] = "NO",
                ["num_of_item"] = model.totalSeat.ToString() ?? "1",
                ["product_name"] = "Bus Ticket",
                ["product_category"] = "Transport",
                ["product_profile"] = "non-physical-goods"
            };

            try
            {
                // Create HttpClient
                using (var client = new HttpClient())
                {
                    // Create form content
                    var content = new FormUrlEncodedContent(postData);

                    // POST to SSLCommerz
                    var response = await client.PostAsync(gatewayUrl, content);
                    var responseString = await response.Content.ReadAsStringAsync();

                    // Parse JSON response
                    var jsonResponse = JsonConvert.DeserializeObject<Dictionary<string, object>>(responseString);

                    // Check if successful
                    if (jsonResponse != null && jsonResponse.ContainsKey("status"))
                    {
                        string status = jsonResponse["status"].ToString();

                        if (status == "SUCCESS")
                        {
                            // Get the Gateway URL
                            string gatewayPageURL = jsonResponse["GatewayPageURL"].ToString();
                            
                            // Redirect to SSLCommerz payment page
                            return Redirect(gatewayPageURL);
                        }
                        else
                        {
                            // Failed to initialize payment
                            TempData["Error"] = "Failed to initialize payment. Please try again.";
                            return RedirectToAction("Info");
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Invalid response from payment gateway.";
                        return RedirectToAction("Info");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Payment gateway error: " + ex.Message;
                return RedirectToAction("Info");
            }
        }






        [HttpPost]
        public IActionResult ProcessToBooking()
        {

         


            try
            {
                // Verify payment with SSLCommerz
                var request = Request.Form;
                string transactionId = request["tran_id"];  
                string valId = request["val_id"]; 
                string status = request["status"];
                string bankTranId = request["bank_tran_id"];
                string paymentMethod = request["card_type"];
              
                var existingBooking = _context.Bookings.FirstOrDefault(b => b.TransactionId == transactionId);
                if (existingBooking != null)
                {
                   
                    return RedirectToAction("PaymentSuccess", new { tran = transactionId });
                }




                //   return Json(transactionId);   
                if (status == "VALID" || status == "VALIDATED")
                {
                    // Verify with SSLCommerz API
                    bool isValid = VerifyPayment(valId, transactionId);  //true
                                                                         //   return Json(isValid);

                    

                    if (isValid)
                    {
                        var panddingBookingData = _context.PendingBookings
                            .Where(p => p.TransactionId == transactionId)
                            .FirstOrDefault();

                        if (panddingBookingData != null)
                        {

                            var sslcommerzViewModel = new SSLCommerceResponseViewModel
                            {
                                Bank_Tran_ID=bankTranId,
                                Payment_Method=paymentMethod
                                
                            };
                            // Create booking in database
                           var isBookingCompleted =CreateBooking(panddingBookingData, transactionId,sslcommerzViewModel);

                            if (isBookingCompleted)
                            {


                              //  return Json(sslcommerzViewModel);
                                ViewBag.Message = "Payment successful! Your ticket has been confirmed.";
                                return RedirectToAction("PaymentSuccess",new {tran=transactionId});
                            }

                          
                        }
                    }
                }

                //remove passernger info if payment faield

                var passengerBookingInf = _context.PendingBookings
                               .Where(p => p.TransactionId == transactionId)
                               .FirstOrDefault();


                if (passengerBookingInf != null)
                {
                    HttpContext.Session.SetInt32("bookedTripId", passengerBookingInf.TripId);
                }

                //if (passengerBookingInf != null)
                //{
                //    var holdingTripSeat = _context.TripSeats
                //        .Where(t => t.HoldByUserId == passengerBookingInf.UserId
                //          && 
                //        )

                //}

                
           if (passengerBookingInf != null)
                {
                    _context.PendingBookings.Remove(passengerBookingInf);
                }

                var passengerBookingSeatList = _context.pendingBookingSeats
                         .Where(ps => ps.TransactionId == transactionId)
                         .ToList();

                if (passengerBookingSeatList != null)
                {
                    _context.pendingBookingSeats.RemoveRange(passengerBookingSeatList);
                }

                     
                    

                _context.SaveChanges();
                TempData["Message"] = "Payment verification failed. Please contact support.";
                return RedirectToAction("PaymentFail");
            }
            catch (Exception)
            {
                TempData["Message"] = "An error occurred. Please contact support.";
                return RedirectToAction("PaymentFail");
            }
        }




        public async Task<byte[]> GenerateTicketPdf(PassengerBookingInfo passengerBookingInfo)
        {

           
            var pdf = new ViewAsPdf("~/Views/Booking/Ticket.cshtml", passengerBookingInfo)
            {

                PageSize = Rotativa.AspNetCore.Options.Size.A4,
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Portrait,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(10, 10, 10, 10)
            };

            return await pdf.BuildFile(ControllerContext);
        }



        //show payment succes page
        [HttpGet]
        public async Task<IActionResult> PaymentSuccess(string tran)
        {




            if (string.IsNullOrEmpty(tran))
            {
                return BadRequest("Transaction ID is required");
            }

            var paymentmodel = _context.Payments
                .Where(p => p.TransactionId == tran)
                .FirstOrDefault();

            if (paymentmodel==null)
            {
                return NotFound("Booking not found for this transaction");
            }

            var userbookingInfo = _context.Bookings
                .Where(b => b.BookingId == paymentmodel.BookingId)
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Bus)
                    .ThenInclude(bus => bus.Company)
                .Include(b => b.Trip)
                    .ThenInclude(t => t.Route)
                    .ThenInclude(r => r.SourceCity)
                .Include(t => t.Trip)
                    .ThenInclude(t => t.Route)
                    .ThenInclude(r => r.DestinationCity)
                .Include(b => b.User)
                .Include(b => b.BookingSeat)
                    .ThenInclude(s => s.Seat)
                .Select(b => new PassengerBookingInfo
                {
                    BookingId = b.BookingId,
                    TransectionId = tran,
                    Status = b.Status,
                    BookingDate = b.BookingDate.ToString("dd MMMM yyyy"),
                    TotalAmount = b.TotalAmount,
                    PassengerName = b.passengerFullName ?? "",
                    PassengerPhone = b.passengerPhone ?? "",
                    PassengerEmail = b.passengerEmail ?? "",
                    BoardingPoint = b.passengerBoardingPoint ?? "",
                    BusName = b.Trip.Bus.Company.CompanyName,
                    BusNumber = b.Trip.Bus.BusNumber,
                    BusType=b.Trip.Bus.Type,
                    SourceCity = b.Trip.Route.SourceCity.CityName,
                    DestinationCity = b.Trip.Route.DestinationCity.CityName,
                    TravelDate = b.Trip.TravelDate.ToString("dd MMMM yyyy"),
                    ArrivalTime = b.Trip.ArrivalTime.ToString(@"hh\:mm"),
                    BookedBy = b.User.FullName,
                    SeatNames = b.BookingSeat.Select(bs => bs.Seat.SeatName).ToList(),
                    ReportingBy = (b.Trip.DepartureTime - TimeSpan.FromMinutes(20)).ToString(@"hh\:mm")
                })
                .FirstOrDefault();

            if (userbookingInfo == null)
            {
                return NotFound("Booking details not found");
            }

           
            if (!string.IsNullOrEmpty(userbookingInfo.BoardingPoint))
            {
                var boardingpoint = userbookingInfo.BoardingPoint.Split('|');
                if (boardingpoint.Length >= 2)
                {
                    userbookingInfo.BoardingPoint = boardingpoint[0];
                    userbookingInfo.DepartureTime = boardingpoint[1];
                }
            }

            try
            {

                if (!paymentmodel.IsTicketSent)
            {
                var pdf = await GenerateTicketPdf(userbookingInfo);

                _sendingPdf.SendTicket(userbookingInfo.PassengerEmail, pdf);

                paymentmodel.IsTicketSent  = true;

                _context.SaveChanges();
            }
          }
            catch (Exception)
            {

                ViewBag.EmailWarning = "Payment successful, but ticket email could not be sent. Please contact support or download your ticket.";


              }


            return View(userbookingInfo);
          
        }



        



        private bool VerifyPayment(string valId, string transactionId)
        {
            try
            {
                string storeId = "easyt69ea00df6be16"; // Replace with your actual store ID
                string storePassword = "easyt69ea00df6be16@ssl"; // Replace with your actual store password

                string verifyUrl = $"https://sandbox.sslcommerz.com/validator/api/validationserverAPI.php?val_id={valId}&store_id={storeId}&store_passwd={storePassword}&v=1&format=json";

                using (var client = new HttpClient())
                {
                    var response = client.GetAsync(verifyUrl).Result;
                    var content = response.Content.ReadAsStringAsync().Result;

                    // Parse JSON response
                    var result = JsonConvert.DeserializeObject<Dictionary<string, object>>(content);

                    if (result != null && result.ContainsKey("status"))
                    {
                        string apiStatus = result["status"].ToString();
                        return apiStatus == "VALID" || apiStatus == "VALIDATED";
                    }
                }

                return false;
            }
            catch
            {
                return false;
            }
        }



        private bool CreateBooking(PendingBooking bookingData, string transactionId,SSLCommerceResponseViewModel sSLCommerceResponseView)
        {

            using (var transaction = _context.Database.BeginTransaction())
            {

               


                try
                {


                    var pendingSeatId = _context.pendingBookingSeats
                      .Where(s => s.TransactionId == transactionId)
                      .Select(s => s.SeatId)
                      .ToList();



                    // check dubble booking  //here is a logic prolem . please solve it tommorow
                    var alreadyBookingSeatList = _context.BookingSeats
                                .Where(bs => bs.TripId == bookingData.TripId
                                && pendingSeatId.Contains(bs.SeatId))
                                .Select(bs => bs.SeatId)
                                .ToList();

                    var bookedStatus = _context.Bookings
                        .Where(b => b.TransactionId == transactionId)
                        .Select(bs => bs.Status)
                        .FirstOrDefault();


                    var heldByOthersSeats = _context.TripSeats
                    .Where(ts => ts.TripId == bookingData.TripId
                     && ts.SeatId != null
                     && pendingSeatId.Contains(ts.SeatId.Value)
                     && ts.HoldByUserId != null
                     && ts.HoldByUserId != bookingData.UserId)
                    .Select(ts => ts.SeatId)
                    .ToList();

                    if ((alreadyBookingSeatList.Any() && bookedStatus=="cancelled") || heldByOthersSeats.Any())
                    {

                        return false;
                    }

                    // ✅ LOCK সহ double booking check (Race Condition fix!)
                    //var seatIds = string.Join(",", pendingSeatId);

                    //var alreadyBookingSeatList = _context.BookingSeats
                    //    .FromSqlRaw(@"
                    //SELECT SeatId 
                    //FROM BookingSeats WITH (UPDLOCK, HOLDLOCK)
                    //WHERE TripId = {0} AND SeatId IN ({1})",
                    //        bookingData.TripId,
                    //        seatIds)
                    //    .Select(bs => bs.SeatId)
                    //    .ToList();

                    //// ✅ Lock সহ held by others check
                    //var heldByOthersSeats = _context.TripSeats
                    //    .FromSqlRaw(@"
                    //SELECT SeatId 
                    //FROM TripSeats WITH (UPDLOCK, HOLDLOCK)
                    //WHERE TripId = {0} 
                    //AND SeatId IN ({1})
                    //AND HoldByUserId IS NOT NULL
                    //AND HoldByUserId != {2}",
                    //        bookingData.TripId,
                    //        seatIds,
                    //        bookingData.UserId)
                    //    .Select(ts => ts.SeatId)
                    //    .ToList();


                    //if (alreadyBookingSeatList.Any() || heldByOthersSeats.Any())
                    //{

                    //    return false;
                    //}

                    // Create new booking
                    var booking = new Booking
                    {
                        TripId = bookingData.TripId,
                        UserId = bookingData.UserId,
                        BookingDate = DateTime.Now,
                        TotalAmount = bookingData.totalAmount,
                        Status = "confirmed",
                        passengerBoardingPoint = bookingData.passengerBoardingPoint,
                        passengerEmail = bookingData.passengerEmail,
                        passengerFullName = bookingData.passengerFullName,
                        passengerPhone = bookingData.passengerPhone,
                        TransactionId = transactionId,
                        CancellationDeadline = DateTime.Now.AddHours(24),


                    };

                    _context.Bookings.Add(booking);
                    _context.SaveChanges();


                    var bookingId = _context.Bookings
                        .Where(t => t.TransactionId == transactionId
                        && t.TripId == bookingData.TripId
                        && t.UserId == bookingData.UserId)
                        .Select(t => t.BookingId)
                       .FirstOrDefault();




                    //insert booking seat to BookingSeat table
                    var bookingSeatList = new List<BookingSeat>();

                    foreach (var seatId in pendingSeatId)
                    {
                        var bookingSeatModel = new BookingSeat
                        {
                            BookingId = bookingId,
                            SeatId = seatId,
                            TripId= bookingData.TripId
                        };

                        bookingSeatList.Add(bookingSeatModel);
                    }

                    //insert user payment
                    var paymentmodel = new Payment
                    {
                        TransactionId = transactionId,
                        PaymentMethod = sSLCommerceResponseView.Payment_Method,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now,
                        BookingId = bookingId,
                        BankTranId=sSLCommerceResponseView.Bank_Tran_ID


                    };

                    _context.BookingSeats.AddRange(bookingSeatList);
                    _context.Payments.Add(paymentmodel);
                    _context.SaveChanges();


                    //update available seat to Trip Table

                    var tripmodel = _context.Trips.FirstOrDefault(t => t.TripId == bookingData.TripId);

                    if (tripmodel != null)
                    {

                        tripmodel.AvailableSeat -= bookingData.TotalSeat;
                        _context.SaveChanges();
                    }


                    //remove holding seat from TripSeatTable
                    var tripSeatList = _context.TripSeats
                        .Where(ts => ts.TripId == bookingData.TripId
                        && ts.HoldByUserId == bookingData.UserId)
                        .ToList();

                    _context.TripSeats.RemoveRange(tripSeatList);
                    _context.SaveChanges();

                    //clear penddingBooking table
                    var pendingBooking = _context.PendingBookings
                        .FirstOrDefault(t => t.TransactionId == transactionId 
                        && t.TripId == bookingData.TripId
                         && t.UserId==bookingData.UserId);

                    if (pendingBooking != null)
                    {
                        _context.Remove(pendingBooking);
                        _context.SaveChanges();
                    }

                    //clear PanddingSeat Table

                    var panddingSeatList = _context.pendingBookingSeats
                     .Where(t => t.TransactionId == transactionId)
                     .ToList();

                    if (panddingSeatList != null)
                    {
                        _context.RemoveRange(panddingSeatList);
                        _context.SaveChanges();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception)
                {

                    transaction.Rollback();
                    return false;

                }
            }
        }


        [HttpGet]
        public IActionResult PaymentFail()
        {

          


            var tripId = HttpContext.Session.GetInt32("bookedTripId");

           var from_to = _context.Trips
                .Where(t => t.TripId == tripId)
                .Include(t => t.Route)
                .ThenInclude(t => t.SourceCity)
                .Include(t => t.Route)
                .ThenInclude(t => t.DestinationCity)
                .Select(t => new PaymentFailViewModel
                {
                   From=t.Route.SourceCity.CityName,
                   To=t.Route.DestinationCity.CityName,
                   TravelDate=t.TravelDate

                }).FirstOrDefault();

          
         
          

            ViewBag.Message = "Payment failed. Please try again.";
            return View(from_to);
        }

        [HttpGet]
        public IActionResult PaymentCancel()
        {
            //if (IsLognedIn())
            //{
            //    return RedirectToAction("Login", "Account");
            //}

            // Clear session data
           // HttpContext.Session.Remove("PendingPayment");
            ViewBag.Message = "Payment cancelled.";
            return View();
        }

        [HttpPost]
        public IActionResult IPN()
        {
            // Instant Payment Notification - for server-to-server communication
            // This is called by SSLCommerz after payment

         

            try
            {
                var request = Request.Form;
                string transactionId = request["tran_id"];
                string status = request["status"];

                if (status == "VALID")
                {
                    var bookingId = HttpContext.Session.GetInt32("finalbookingId");
                    // Update booking status if needed
                    var booking = _context.Bookings.FirstOrDefault(b => b.BookingId==bookingId);
                    if (booking != null && booking.Status != "paid")
                    {
                       
                        booking.Status = "confirmed";
                        _context.SaveChanges();
                    }
                }

                return Ok();
            }
            catch
            {
                return BadRequest();
            }
        }


    }
}

//var options = new System.Text.Json.JsonSerializerOptions
//{
//    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
//    WriteIndented = true
//};



//string json = System.Text.Json.JsonSerializer.Serialize(searchResult, options);
//return Content(json, "application/json");


//foreach (var seat in passengerTripInfoView.Seats)
//{
//    Console.WriteLine($"SeatId: {seat.SeatId}, Name: {seat.SeatName}");
//}