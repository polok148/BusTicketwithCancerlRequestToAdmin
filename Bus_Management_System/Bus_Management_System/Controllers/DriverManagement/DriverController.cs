using Bus_Management_System.Models;
using Bus_Management_System.Models.DriverViewModel;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers.DriverManagement
{
    public class DriverController : Controller
    {
        private DBConnection _context;
        public DriverController() { 
          _context=new DBConnection();
        }

        [HttpGet]
        public IActionResult GetAllDriver(int? page)
        {
            try
            {
                var drivers = _context.Drivers.ToList();
                ViewBag.TotalDriver = drivers.Count;

                var pageNumber = page ?? 1; // if no page is specified, default to 1
                var pageSize = 5;
                var items = drivers; // your data source (e.g., from a database)
                var pagedList = items.ToPagedList(pageNumber, pageSize);

                return View(pagedList);
               
            }
            catch (Exception) {
                return RedirectToAction("ServerError", "Error");
            }
           
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DriverViewModel driverViewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(driverViewModel);
                }

                bool is_Email_PhoneExist=_context.Drivers
                    .Any(d=>d.DriverEmail==driverViewModel.DriverEmail 
                                  || d.DriverPhone==driverViewModel.DriverPhone);

                if (is_Email_PhoneExist) { 
                  
                    ViewBag.Error= "A driver with the same email or phone number already exists.";
                    return View(driverViewModel);

                }

                var drivermodel = new Driver
                {
                    FullName = driverViewModel.FullName,
                    DriverEmail=driverViewModel.DriverEmail,
                    DriverPhone=driverViewModel.DriverPhone,
                    DriverStatus=driverViewModel.DriverStatus
                };

                _context.Drivers.Add(drivermodel);
                _context.SaveChanges();
                TempData["Success"] = "Driver has been added successfully.";
                return RedirectToAction("GetAllDriver","Driver");
            }
            catch (Exception) {

                return RedirectToAction("ServerError","Error");
            }
            
        }


        [HttpGet]
        public IActionResult Update(int id) { 

            var driver=_context.Drivers
                .Where(d=>d.DriverId==id)
                .FirstOrDefault();

            if (driver == null)
            {
                return RedirectToAction("ServerError", "Error");
            }

            var driverviewmodel = new UpdateViewModel
            {
                DriverId=driver.DriverId,
                FullName=driver.FullName,
                DriverEmail=driver.DriverEmail,
                DriverPhone=driver.DriverPhone,
                DriverStatus=driver.DriverStatus,

            };

          
            return View(driverviewmodel);
        }


        [HttpPost]
        public IActionResult Update(UpdateViewModel updateViewModel)
        {
            if (!ModelState.IsValid) { 

              return View(updateViewModel);
            }


            var driver = _context.Drivers
                .Where(d => d.DriverId == updateViewModel.DriverId)
                .FirstOrDefault();

            if (driver == null) {

                return RedirectToAction("ServerError", "Error");
            }

            driver.FullName=updateViewModel.FullName;
            driver.DriverEmail=updateViewModel.DriverEmail;
            driver.DriverPhone=updateViewModel.DriverPhone;
            driver.DriverStatus=updateViewModel.DriverStatus;

            _context.SaveChanges();
            TempData["Success"] = "Driver has been update successfully.";
            return RedirectToAction("GetAllDriver", "Driver");
        }
    }
}


//var options = new System.Text.Json.JsonSerializerOptions
//{
//    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
//    WriteIndented = true
//};

//string json = System.Text.Json.JsonSerializer.Serialize(driver, options);
//return Content(json, "application/json");