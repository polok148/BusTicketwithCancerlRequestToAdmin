using Bus_Management_System.Models;
using Bus_Management_System.Models.TicketsBookingViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers.BookingManagement
{
    public class TicketBookingController : Controller
    {
        private DBConnection _context;
        public TicketBookingController() { 

             _context=new DBConnection();   
         }

        public bool IsAdminlogined()
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return true;
            }
            else
            {
                return false;
            }

        }



        [HttpGet]
        public IActionResult GetAllTickets(int? page)
        {

            if (IsAdminlogined())
            {
                return RedirectToAction("login", "Admin");
            }


          //  var twoMonthsAgo=DateTime.Today.AddMonths(-2);
         
          var bookingList = _context.Bookings
         //  .Where(b=>b.BookingDate>=twoMonthsAgo && b.BookingDate<=DateTime.Today)
    .Include(b => b.User)
    .Include(b=>b.Payment)
    .Include(b => b.Trip)
        .ThenInclude(t => t.Bus)
    .Include(b => b.Trip)
        .ThenInclude(t => t.Route)
            .ThenInclude(r => r.SourceCity)
    .Include(b => b.Trip)
        .ThenInclude(t => t.Route)
            .ThenInclude(r => r.DestinationCity)
    .Include(b => b.BookingSeat)
        .ThenInclude(bs => bs.Seat)
    .Select(b => new TicketsViewModel
    {
        BookingId = b.BookingId,
        FullName = b.User.FullName,
        UserPhone = b.User.UserPhone,
        BusNumber = b.Trip.Bus.BusNumber,
        From = b.Trip.Route.SourceCity.CityName,
        To= b.Trip.Route.DestinationCity.CityName,
        TravelDate = b.Trip.TravelDate,
        Seats = string.Join(", ", b.BookingSeat.Select(bs => bs.Seat.SeatName)),
        TotalAmount = b.TotalAmount,
        Status = b.Status,
        TransactionId= b.TransactionId,
        BookingDate= b.BookingDate,
        RefundStatus=b.Payment.RefundStatus ?? "N/A"

    })
    .ToList();

            var activeTickets = _context.Bookings
       .Include(b => b.Trip)
       .Where(b => b.Status == "Confirmed"
        && b.Trip.TravelDate >= DateOnly.FromDateTime(DateTime.Today))
       .Count();
            ViewBag.ActiveTickets = activeTickets;  

            var pageNumber = page ?? 1;
            var pageSize = 5;
            var items = bookingList; 
            var pagedList = items.ToPagedList(pageNumber, pageSize);


            return View(pagedList);
        }
    }
}

//var options = new System.Text.Json.JsonSerializerOptions
//{
//    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
//    WriteIndented = true
//};

//string json = System.Text.Json.JsonSerializer.Serialize(bookingList, options);
//return Content(json, "application/json");