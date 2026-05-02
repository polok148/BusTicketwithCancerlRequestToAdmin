using Bus_Management_System.Models;
using Bus_Management_System.Models.EastTripManagementViewModel;
using Bus_Management_System.OtpServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rotativa.AspNetCore;
namespace Bus_Management_System.Controllers.EasyTripBDlManagement
{
    public class BookingController : Controller
    {
        private DBConnection _context;

       
        public BookingController()
        {

            _context = new DBConnection();
           
        }


        private bool IsLognedIn()
        {

            return string.IsNullOrEmpty(Request.Cookies["userEmail"]);

        }

        public IActionResult Invoice(string tran)
        {

            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }


            if (string.IsNullOrEmpty(tran))
            {
                return BadRequest("Transaction ID is required");
            }

            var paymentmodel = _context.Payments
                .Where(p => p.TransactionId == tran)
                .Select(p => new Payment
                {
                    BookingId = p.BookingId,
                    IsTicketSent = p.IsTicketSent
                })
                .FirstOrDefault();

            if (paymentmodel == null)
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
                    BusType = b.Trip.Bus.Type,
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

           return View(userbookingInfo);

        }

        [HttpGet]
        public IActionResult Cancel()
        {
            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }


       public IActionResult Search(string trn,string mobile)
        {

            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(trn) || string.IsNullOrEmpty(mobile))
            {
                return Json(new
                {
                    title = "Required",
                    success = false,
                    message = "Transaction Id and Phone is required"
                });
            }



            var userEmail = Request.Cookies["userEmail"];

            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login", "Account");
            }



            if (userEmail != null)
            {

                var isUserValid = _context.Bookings
                        .Where(b => b.TransactionId == trn)
                        .Include(b => b.User)
                        .Select(b => b.User.UserEmail)
                        .FirstOrDefault();

                if (userEmail != isUserValid)
                {
                    return Json(new
                    {
                        title = "Warning",
                        success = false,
                        message = "You are not authorized to access this ticket."
                    });
                }
            }





            var bookedTicket = (from p in _context.Payments
                                where p.TransactionId == trn 

                                join b in _context.Bookings on p.BookingId equals b.BookingId
                                join t in _context.Trips on b.TripId equals t.TripId
                                join r in _context.Routes on t.RouteId equals r.RouteId
                                join sc in _context.Cities on r.SourceCityId equals sc.CityId
                                join ds in _context.Cities on r.DestinationCityId equals ds.CityId
                                join bus in _context.Buses on t.BusId equals bus.BusId
                                join com in _context.BusCompanies on bus.BusCompanyId equals com.BusCompanyId
                                join bs in _context.BookingSeats on b.BookingId equals bs.BookingId
                                join seat in _context.Seats on bs.SeatId equals seat.SeatId

                                where b.passengerPhone==mobile
                              
                                select new
                                {
                                    p.TransactionId,
                                    b.BookingId,
                                    b.passengerFullName,
                                    SourceCity = sc.CityName,
                                    DestinationCity = ds.CityName,
                                    t.TravelDate,
                                    b.TotalAmount,
                                    com.CompanyName,
                                    bus.BusNumber,
                                    bus.Type,
                                    b.BookingDate,
                                    SeatName = seat.SeatName,
                                    bookingStatus =b.Status,
                                    cancellationDateLine=b.CancellationDeadline,
                                    refundStatus=p.RefundStatus
                                    
                                })
                    .ToList()
                    .GroupBy(x => new
                    {
                        x.TransactionId,
                        x.BookingId,
                        x.passengerFullName,
                        x.SourceCity,
                        x.DestinationCity,
                        x.TravelDate,
                        x.TotalAmount,
                        x.CompanyName,
                        x.BusNumber,
                        x.Type,
                        x.BookingDate,
                        x.bookingStatus,
                        x.cancellationDateLine,
                        x.refundStatus
                       
                    })
                    .Select(g => new
                    {
                        Tran = g.Key.TransactionId,
                        passengerName = g.Key.passengerFullName,
                        sourceCity = g.Key.SourceCity,
                        destinationCity = g.Key.DestinationCity,
                        travelDate = g.Key.TravelDate,
                        amount = g.Key.TotalAmount,
                        busName = g.Key.CompanyName,
                        busNumber = g.Key.BusNumber,
                        busType = g.Key.Type,
                        bookingDate = g.Key.BookingDate,
                       
                        seatList = g.Select(x => x.SeatName).ToList(),
                        bookingstatus=g.Key.bookingStatus,
                        cancelationDateLine=g.Key.cancellationDateLine,
                        refundStatus=g.Key.refundStatus
                    })
                    .ToList();


            if (!bookedTicket.Any())
            {
                return Json(new
                {
                    title = "Not Found",
                    success = false,
                    message = "No ticket found with this Transaction ID and Mobile"
                });
            }


            var firstTicket = bookedTicket.FirstOrDefault();

            if (firstTicket != null && firstTicket.cancelationDateLine <= DateTime.Now)
            {
                return Json(new
                {
                    title="expired",
                    success = false,
                    message = "Cancellation deadline has expired."
                });
            }



            return Json(new
            {
                success = true,
                ticket=bookedTicket
            });
        }


        [HttpPost]
        public IActionResult CancelTicket(string trn)
        {

            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }


            if (string.IsNullOrEmpty(trn))
            {
                return Json(new
                {
                    title = "Required",
                    success = false,
                    message = "Transaction Id is required."
                });
            }




            var bookedTicket=_context.Payments
                            .Where(p=>p.TransactionId== trn)
                            .Include(p=>p.Booking)
                            .FirstOrDefault();

            if (bookedTicket == null)
            {
                return Json(new
                {
                    title = "Not Found",
                    success = false,
                    message = "No ticket found with this Transaction ID"
                });
            }


            if (bookedTicket.Booking.Status== "cancelled")
            {
                return Json(new
                {
                    title = "Already Cancelled",
                    success = false,
                    message = "This ticket is already cancelled. No further action is required."
                });
            }


            if (bookedTicket.Booking.CancellationDeadline <= DateTime.Now) {

                return Json(new
                {
                    title = "expired",
                    success = false,
                    message = "Cancellation deadline has expired."
                });

            }



            var totalSeat = _context.BookingSeats
                .Count(bs => bs.BookingId == bookedTicket.BookingId);
              

            if (totalSeat==0) {

                return Json(new
                {
                    title = "No Seat Found",
                    success = false,
                    message = "No booked seats found for this ticket."
                });

            }

             var tripmodel = _context.Trips
                .Where(t => t.TripId == bookedTicket.Booking.TripId)
                .FirstOrDefault();


            

            if (tripmodel == null) {

                return Json(new
                {
                    title = "No Trip Found",
                    success = false,
                    message = "No trip found for this ticket."
                });

            }

            tripmodel.AvailableSeat += totalSeat;

            bookedTicket.RefundStatus = "pending";
            bookedTicket.Booking.Status = "cancelled";
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                message = "Cancellation request submitted"
            });
        }


    }
}
