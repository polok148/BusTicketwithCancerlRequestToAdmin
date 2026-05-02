using Bus_Management_System.Models;
using Bus_Management_System.Models.TripViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using X.PagedList.Extensions;


namespace Bus_Management_System.Controllers.TravelSchedulesManagement
{
    public class TravelSchedulesController : Controller
    {
        private DBConnection _context;
        public TravelSchedulesController()
        {
            _context = new DBConnection();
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
        public IActionResult GetAllTravelTrips(int? page )
        {
            if (IsAdminlogined())
            {
                return RedirectToAction("login", "Admin");
            }

            var dateonly=DateOnly.FromDateTime(DateTime.Today);
            var threeMonthsAgo=dateonly.AddMonths(-4);
          

            var alltrips = _context.Trips
                .Where(t=>t.TravelDate>=threeMonthsAgo)
                
                .Include(r => r.Route)
                .ThenInclude(r => r.SourceCity)
                .Include(r => r.Route)
                .ThenInclude(r=>r.DestinationCity)
                .OrderBy(r=>r.Status)
                .ThenBy(r=>r.TravelDate)
                .ToList();

                ViewBag.ActiveTrip=alltrips.Count(t=>t.Status==1);
            var pageNumber = page ?? 1; // if no page is specified, default to 1
            var pageSize = 5;
            var items = alltrips; // your data source (e.g., from a database)
            var pagedList = items.ToPagedList(pageNumber, pageSize);


            return View(pagedList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (IsAdminlogined())
            {
                return RedirectToAction("login", "Admin");
            }

            try
            {
                var routeviewmodel = new TripRouteBusDriverViewModel
                {
                    TravelDate = DateOnly.FromDateTime(DateTime.Today)
                };
                    
                routeviewmodel.Routes = _context.Routes.Where(r=>r.RouteStatus==1)
                       .Include(r => r.SourceCity)
                       .Include(r => r.DestinationCity)
                       .ToList();

                routeviewmodel.Buses=_context.Buses.Where(b=>b.Status==1)
                             .Include(b=>b.Company)
                             .ToList();

                routeviewmodel.Drivers=_context.Drivers.Where(d=>d.DriverStatus==1).ToList();

                return View(routeviewmodel);
            }
            catch (Exception) {

                return RedirectToAction("ServerError","Error");
            }

          
        }

        //function to load dropdowndata
        private void LoadDropdownData(TripRouteBusDriverViewModel model)
        {

           

            model.Routes = _context.Routes.Where(r => r.RouteStatus == 1)
                         .Include(r => r.SourceCity)
                         .Include(r => r.DestinationCity)
                         .ToList();

                model.Buses = _context.Buses.Where(b => b.Status == 1)
                             .Include(b => b.Company)
                             .ToList();

                model.Drivers = _context.Drivers.Where(d => d.DriverStatus == 1).ToList();

                model.TravelDate = DateOnly.FromDateTime(DateTime.Today);
           
        }



        [HttpPost]
       
        public IActionResult Create(TripRouteBusDriverViewModel tripRouteBusDriver)
        {
            if (IsAdminlogined())
            {
                return RedirectToAction("login", "Admin");
            }

            try
            {

                if (!ModelState.IsValid) {

                LoadDropdownData(tripRouteBusDriver);
             
               return View(tripRouteBusDriver);
            }

            var currentdate=DateOnly.FromDateTime(DateTime.Today);

            if (tripRouteBusDriver.TravelDate<currentdate) {

                LoadDropdownData(tripRouteBusDriver);
                ViewBag.Error = "Travel date must be today or future.";
                return View(tripRouteBusDriver);
            }

            //if (tripRouteBusDriver.ArrivalTime <= tripRouteBusDriver.DeparetureTime)
            //{
            //    ViewBag.Error = "Arrival time must be greater than departure time.";
            //    LoadDropdownData(tripRouteBusDriver);
            //    return View(tripRouteBusDriver);
            //}

        
                var availableseat = _context.Buses
                    .Where(b => b.BusId == tripRouteBusDriver.BusId)
                    .Select(b => b.Capacity).FirstOrDefault();

                var tripmodel = new Trip
                {
                    BusId = tripRouteBusDriver.BusId,
                    RouteId = tripRouteBusDriver.RouteId,
                    DepartureTime = tripRouteBusDriver.DeparetureTime,
                    ArrivalTime = tripRouteBusDriver.ArrivalTime,
                    DriverId = tripRouteBusDriver.DriverId,
                    AvailableSeat = availableseat,
                    TravelDate = tripRouteBusDriver.TravelDate,
                    FareAmount = tripRouteBusDriver.FareAmount,
                    Status=tripRouteBusDriver.Status
                };

                _context.Add(tripmodel);
                _context.SaveChanges();
                TempData["Success"] = "Trip schedule created successfully.";
                return RedirectToAction("GetAllTravelTrips", "TravelSchedules");
            }
            catch (Exception) {

                return RedirectToAction("ServerError", "Error");
            }
        }

        [HttpGet]
        public IActionResult Overview(int tripId) {

            if (IsAdminlogined())
            {
                return RedirectToAction("login", "Admin");
            }


            try
            {
                var isTripExist=_context.Trips.Any(t=>t.TripId == tripId);
                if (!isTripExist)
                {
                    return RedirectToAction("ServerError", "Error");
                }

                var tripoverview = _context.Trips.AsNoTracking()
                                   .Where(t => t.TripId == tripId)
                                   .Include(t => t.Bus)
                                   .ThenInclude(b=>b.Company)
                                   .Include(t => t.Route)
                                    .ThenInclude(r=>r.SourceCity)
                                    .Include(t => t.Route)
                                    .ThenInclude(t=>t.DestinationCity)
                                    .Include(t => t.Driver)
                                     .Select(t => new TripOverViewModel
                                     {
                                         TripId = t.TripId,
                                         TravelDate = t.TravelDate.ToString("dd MMM yyyy"),
                                         DepartureTime = t.DepartureTime,
                                         ArrivalTime = t.ArrivalTime,
                                         AvailableSeat = t.AvailableSeat,
                                         FareAmount = t.FareAmount,
                                         RouteId = t.RouteId,
                                         SourceCity = t.Route.SourceCity.CityName,
                                         DestinationCity = t.Route.DestinationCity.CityName,
                                         BusId = t.BusId,
                                         BusNumber =t.Bus.BusNumber,
                                         BusName=t.Bus.Company.CompanyName,
                                         Type = t.Bus.Type,
                                         DriverId = t.Driver.DriverId,
                                         FullName=t.Driver.FullName,
                                         DriverEmail= t.Driver.DriverEmail,
                                         DriverPhone= t.Driver.DriverPhone
                                     })
                                    .FirstOrDefault();

                            return View(tripoverview);
             }
            catch (Exception) {
                return RedirectToAction("ServerError","Error");
            }
           
        }
    }
}


//var options = new System.Text.Json.JsonSerializerOptions
//{
//    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
//    WriteIndented = true
//};

//string json = System.Text.Json.JsonSerializer.Serialize(tripoverview, options);
//return Content(json, "application/json");