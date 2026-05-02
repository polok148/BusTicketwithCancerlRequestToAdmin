using Bus_Management_System.Models;
using Bus_Management_System.Models.CityViewModel;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers
{
    public class CityController : Controller
    {
        private DBConnection _Context;

        public CityController()
        {
            _Context = new DBConnection();
        }

        //function to show all cities
        [HttpGet]
        public IActionResult GetAllCities(int? page)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");      
            }

            List<City> cities = new List<City>();
          try
            {

                cities = _Context.Cities.ToList();
                ViewBag.Totalcity=cities.Count;


                var pageNumber = page ?? 1; // if no page is specified, default to 1
                var pageSize = 5;
                var items = cities; // your data source (e.g., from a database)
                var pagedList = items.ToPagedList(pageNumber, pageSize);
                return View(pagedList);
            }
            catch (Exception) {

                return RedirectToAction("ServerError", "Error"); ;
            }
           
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            return View();
        }

        // Handle form submission
        [HttpPost]
        public IActionResult Create(CityViewModelcs cityViewModel)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }


            if (!ModelState.IsValid)
            {
                return View(cityViewModel);
            }

            try
            {
                bool isCity_exist = _Context.Cities.Any(city => city.CityName == cityViewModel.CityName);

                if (isCity_exist)
                {
                    ViewBag.CityExist = "This city already exists. Please enter a different city name.";
                    return View(cityViewModel);
                }

                var citymodel = new City
                {
                    CityName=cityViewModel.CityName
                };

                _Context.Add(citymodel);
                _Context.SaveChanges();
                TempData["Success"] = "The city has been added successfully.";

            }
            catch (Exception)
            {
                return RedirectToAction("ServerError", "Error"); 
            }

            return RedirectToAction("GetAllCities","City");
        }



        [HttpGet]
        public IActionResult Update(int Id)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }



            try
            {
                var city = _Context.Cities.Find(Id);

                if (city == null)
                {
                    return RedirectToAction("ServerError", "Error");
                }
                var Updateviewmodel = new UpdateViewModel
                {
                    Id = Id,
                    CityName = city.CityName
                };

                return View(Updateviewmodel);

            }
            catch (Exception)
            {
               
                return RedirectToAction("ServerError", "Error");
            }
        }


        [HttpPost]
        public IActionResult Update(UpdateViewModel updateView)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            if (!ModelState.IsValid)
            {
               
                return View(updateView);    
            }


            try
            {
                var city = _Context.Cities.Find(updateView.Id);

                if (city == null)
                {
                    return RedirectToAction("ServerError", "Error");
                }

                city.CityName= updateView.CityName;
                _Context.SaveChanges();

                TempData["Success"] = "The city has been updated successfully.";
                return RedirectToAction("GetAllCities", "City");

            }
            catch (Exception)
            {

                return RedirectToAction("ServerError", "Error");
            }



        }
    }
}
