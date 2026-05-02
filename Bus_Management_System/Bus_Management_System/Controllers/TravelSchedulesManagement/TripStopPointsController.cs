using Bus_Management_System.Models;
using Bus_Management_System.Models.TripViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bus_Management_System.Controllers.TravelSchedulesManagement
{
    public class TripStopPointsController : Controller
    {
        private DBConnection _context;

        public TripStopPointsController()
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
        public IActionResult GetAllStopPoints(int tripId,int routeId)
        {
            if (IsAdminlogined())
            {
              return  RedirectToAction("login", "Admin");
            }

            var route_boardingpoint = _context.Trips
                       .Where(t => t.TripId == tripId)
                       .Include(t => t.Route)
                       .ThenInclude(r => r.SourceCity)
                       .Include(t => t.Route)
                        .ThenInclude(r => r.DestinationCity)
                        .Include(t => t.TripBoardingPoint)
                        .ThenInclude(t => t.BoardingPoint)
                        .Select(t => new TripStopPointViewModel
                        {
                            Source = t.Route.SourceCity.CityName,
                            Destination = t.Route.DestinationCity.CityName,
                            TravelDate = t.TravelDate,
                            DepartureTime = t.DepartureTime,
                            ArrivalTime = t.ArrivalTime,
                            TripBoardingPoints = t.TripBoardingPoint

                        }).FirstOrDefault();


            var departure_arrivaltime = _context.TripBoardingPoints
                .Where(t => t.TripId == tripId)
                .Select(t => new TripBoardingPoint
                {
                    BoardingTime = t.BoardingTime,
                    TripBoardingPointId = t.TripBoardingPointId
                }).OrderBy(t => t.TripBoardingPointId).LastOrDefault();

            if(departure_arrivaltime != null)
            {
                ViewBag.Departure_ArrivalTime = departure_arrivaltime.BoardingTime;
            }

            //var options = new System.Text.Json.JsonSerializerOptions
            //{
            //    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
            //    WriteIndented = true
            //};

            //string json = System.Text.Json.JsonSerializer.Serialize(route_boardingpoint, options);
            //return Content(json, "application/json");

            //if (!isRouteExist)
            //{
            //    return RedirectToAction("ServerError", "Error");
            //}

       

            ViewBag.TripId = tripId;

            return View(route_boardingpoint);
        }



        [HttpGet]
        public IActionResult Create(int tripId,TimeSpan? time)
        {
            if (IsAdminlogined()) {
               return RedirectToAction("login", "Admin");
            }

            var isTripExist = _context.Trips.Any(t => t.TripId == tripId);
            if (!isTripExist)
            {
                return RedirectToAction("ServerError", "Error");
            }


            var boardingpoint =_context.BoardingPoints.ToList();


          var tripstoppointviewmodel = _context.Trips
                .Where(t => t.TripId == tripId)
                .Select(t => new TripStopPointViewModel
                {
                    DepartureTime=t.DepartureTime, 
                    ArrivalTime=t.ArrivalTime,

                    BoardingPoints = boardingpoint 
                    
                }).FirstOrDefault();

           
          
                ViewBag.Departure_ArrivalTime = time;
            

          
            ViewBag.TripId = tripId;

            return View(tripstoppointviewmodel);
        }


        public TripStopPointViewModel Check_Departure_Arrivaltime(int tripiId)
        {
            var boardingpoint = _context.BoardingPoints.ToList();

            var tripstopviewmodel = _context.Trips
                   .Where(t => t.TripId == tripiId)
             .Select(t => new TripStopPointViewModel
             {
                 DepartureTime = t.DepartureTime,
                 ArrivalTime = t.ArrivalTime,

                 BoardingPoints = boardingpoint

             }).FirstOrDefault();

          return tripstopviewmodel;
        }

          
           

        [HttpPost]
        public IActionResult Create(TripStopPointViewModel tripStopPointView)
        {
            if (IsAdminlogined())
            {
               return RedirectToAction("login", "Admin");
            }


            var tripviewmodel = Check_Departure_Arrivaltime(tripStopPointView.TripId);

            if (tripviewmodel==null)
            {
                return RedirectToAction("ServerError", "Error");
            }


            ViewBag.TripId = tripStopPointView.TripId;

            if (!ModelState.IsValid) {

                return View(tripviewmodel);
            }

            


            //if (tripStopPointView?.DepartureTime < tripviewmodel.ArrivalTime) {

            //    ViewBag.Error = "Stop point time must be between trip departure and arrival time.";
            //    return View(tripviewmodel);
            //}

            //if (tripStopPointView?.DepartureTime > tripviewmodel.ArrivalTime)
            //{

            //    ViewBag.Error = "Stop point time must be between trip departure and arrival time.";

            //    return View(tripviewmodel);
            //}



            var ispoint_exist = _context.TripBoardingPoints
                .Any(t => t.TripId == tripStopPointView.TripId
                && t.BoardingPointId == tripStopPointView.BoardingPointId);


            if (ispoint_exist)
            {
                ViewBag.Error = "This Stop Point already exists for this trip.";
                return View(tripviewmodel);
            }


            var tripboardingmodel = new TripBoardingPoint
                {
                TripId=tripStopPointView.TripId,
                BoardingPointId=tripStopPointView.BoardingPointId ?? 0,
                BoardingTime=tripStopPointView.DepartureTime.Value,
                Type=tripStopPointView.Type

            };

            _context.Add(tripboardingmodel);
            _context.SaveChanges();

            TempData["Success"] = "The Stop Point created successfully.";



            return RedirectToAction("GetAllStopPoints","TripStopPoints", new { tripId = tripStopPointView.TripId});
        }
    }
}
