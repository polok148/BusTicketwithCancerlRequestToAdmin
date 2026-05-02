using Bus_Management_System.Models;
using Bus_Management_System.Models.RouteViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;



namespace Bus_Management_System.Controllers.RouteManagement
{
    public class RouteController : Controller
    {
        private DBConnection _context;
        public RouteController() { 
           _context=new DBConnection();
        }


        [HttpGet]
        public IActionResult GetAllRoute(int? page)
        {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            try
            {
                 var allroute = _context.Routes
                    .Include(r => r.SourceCity)
                    .Include(r => r.DestinationCity)
                    .ToList();
                  ViewBag.TotalRoute=allroute.Count;

                var pageNumber = page ?? 1; // if no page is specified, default to 1
                var pageSize = 5;
                var items = allroute; // your data source (e.g., from a database)
                var pagedList = items.ToPagedList(pageNumber, pageSize);

                return View(pagedList);
               
                    

            }
            catch (Exception) {
                return RedirectToAction("ServerError","Error");
            }

           
        }


        [HttpGet]
        public IActionResult Create()
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login","Admin");
            }

            try
            {
                var routeviewmodel=new RouteViewModel();

                 routeviewmodel.Cities = _context.Cities.ToList();


                return View(routeviewmodel);
            }
            catch (Exception) {
                return RedirectToAction("ServerError", "Error");
            }
           
        }

        [HttpPost]
        public IActionResult Create(RouteViewModel routeViewModel)
        {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            try
            {
                if (!ModelState.IsValid)
                {
                    routeViewModel.Cities = _context.Cities.ToList();
                    return View(routeViewModel);
                }

                if (routeViewModel.SourceCityId == routeViewModel.DestinationCityId)
                {
                    routeViewModel.Cities = _context.Cities.ToList();
                    ViewBag.Error = "Source and Destination must be different.";
                    return View(routeViewModel);
                }

                bool is_Route_Exist = _context.Routes
                    .Any(r => r.SourceCityId == routeViewModel.SourceCityId
                    && r.DestinationCityId == routeViewModel.DestinationCityId);

                if (is_Route_Exist) {
                    routeViewModel.Cities = _context.Cities.ToList();
                    ViewBag.Error = "The selected route already exists. Please choose a different route.";
                    return View(routeViewModel);
                }

                var route = new Bus_Management_System.Models.Route();

                    route.SourceCityId=routeViewModel.SourceCityId;
                    route.DestinationCityId=routeViewModel.DestinationCityId;
                    route.RouteStatus = routeViewModel.RouteStatus;
                   _context.Add(route);
                   _context.SaveChanges();
                 TempData["Success"] = "The route has been added successfully.";
                return RedirectToAction("GetAllRoute","Route");

            }
            catch (Exception) { 
               return RedirectToAction("ServerError", "Error");
            }
        }


        [HttpGet]
        public IActionResult Update(int Id)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            var route=_context.Routes.Find(Id);

            var cityList= _context.Cities.ToList();
            if (route == null) {
                return RedirectToAction("ServerError", "Error");
            }

            var updateviewmodel = new UpdateViewModel
            {
                RouteId = route.RouteId,
                SourceCityId = route.SourceCityId,
                DestinationCityId = route.DestinationCityId,
                RouteStatus = route.RouteStatus,
                Cities = cityList

            };
           
            return View(updateviewmodel);
        }

        [HttpPost]
        public IActionResult Update(UpdateViewModel updateViewModel)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            if (!ModelState.IsValid) {
                var cityList = _context.Cities.ToList();
                if (cityList == null) {
                    return RedirectToAction("ServerError", "Error");
                }
                updateViewModel.Cities = cityList;
                return View(updateViewModel);
            }

            if (updateViewModel.SourceCityId==updateViewModel.DestinationCityId)
            {
                var cityList = _context.Cities.ToList();
                if (cityList == null)
                {
                  return RedirectToAction("ServerError", "Error");
                }

                updateViewModel.Cities = cityList;
                ViewBag.Error = "Source and Destination must be different.";
                return View(updateViewModel);
            }

            var routemodel=_context.Routes.Find(updateViewModel.RouteId);

            if (routemodel == null)
            {
                return RedirectToAction("ServerError", "Error");
            }

            routemodel.SourceCityId=updateViewModel.SourceCityId;
            routemodel.DestinationCityId=updateViewModel.DestinationCityId;
            routemodel.RouteStatus=updateViewModel.RouteStatus;

            _context.SaveChanges();
            TempData["Success"] = "The route has been updated successfully.";
            return RedirectToAction("GetAllRoute","Route");
         
        }

    }
}

//var options = new System.Text.Json.JsonSerializerOptions
//{
//    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
//    WriteIndented = true
//};

//string json = System.Text.Json.JsonSerializer.Serialize(updateViewModel, options);
//return Content(json, "application/json");