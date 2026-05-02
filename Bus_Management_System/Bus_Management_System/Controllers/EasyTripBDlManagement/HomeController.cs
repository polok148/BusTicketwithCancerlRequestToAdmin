using Bus_Management_System.Models;
using Bus_Management_System.Models.EastTripManagementViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Bus_Management_System.Controllers.EasyTripBDManagement
{
    public class HomeController : Controller
    {
        private DBConnection _context;
        
      public HomeController() { 
           
           _context = new DBConnection();
        }


        public bool IsLognedIn()
        {

            return string.IsNullOrEmpty(Request.Cookies["userEmail"]);

        }



        [HttpGet]
        public IActionResult Index()
        {

            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }


            List<RecentSearchViewModel> recentSearches = new List<RecentSearchViewModel>();

            var cookie = Request.Cookies["RecentSearch"];

            if (!string.IsNullOrEmpty(cookie))
            {
                recentSearches = JsonSerializer.Deserialize<List<RecentSearchViewModel>>(cookie)
                    ?? new List<RecentSearchViewModel>();
            }


           

            var cityList=_context.Cities
                .Select(c=>c.CityName).ToList();
            var cityListViewmodel = new cityListViewModel
            {
                cityList = cityList,
                recentSearches = recentSearches

            };

     
            return View(cityListViewmodel);
        }

        [HttpPost]
        public IActionResult Index(cityListViewModel cityListViewModel)
        {


            if (IsLognedIn())
            {
                return RedirectToAction("Login", "Account");
            }


            if (!ModelState.IsValid)
            {
                List<RecentSearchViewModel> recentSearches = new List<RecentSearchViewModel>();

                var cookie = Request.Cookies["RecentSearch"];

                if (!string.IsNullOrEmpty(cookie))
                {
                    recentSearches = JsonSerializer.Deserialize<List<RecentSearchViewModel>>(cookie)
                        ?? new List<RecentSearchViewModel>();
                }

                var cityList = _context.Cities
                .Select(c => c.CityName).ToList();
                cityListViewModel.cityList = cityList;
                cityListViewModel.recentSearches = recentSearches;

                return View(cityListViewModel);
            }



        return RedirectToAction("SearchResult","BusTrip", new { from = cityListViewModel.from, to = cityListViewModel.to, travelDate = cityListViewModel.TravelDate });
        }

}
}
