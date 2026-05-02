using Bus_Management_System.Models;
using Bus_Management_System.Models.BusManagement;
using Microsoft.AspNetCore.Mvc;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers.BusCompanyManagement
{
    public class BusCompanyController : Controller
    {
        private DBConnection _context;



        public BusCompanyController()
        {
            _context = new DBConnection();
        }




        [HttpGet]
        public IActionResult GetAllCompany(int? page)
        {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            try
            {
                var allcompany = _context.BusCompanies.ToList();
                ViewBag.TotalCompany=allcompany.Count;

                var pageNumber = page ?? 1; // if no page is specified, default to 1
                var pageSize = 5;
                var items = allcompany; // your data source (e.g., from a database)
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
                return RedirectToAction("login", "Admin");
            }

            return View();
        }



        [HttpPost]
        public IActionResult Create(BusCompanyViewModel busCompanyViewModel)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            if (!ModelState.IsValid)
            {
                return View(busCompanyViewModel);   
            }

            try
            {

                 bool is_Bus_Exist = _context.BusCompanies
                    .Any(c => c.CompanyName.ToLower() == busCompanyViewModel.BusName.ToLower());

                if (is_Bus_Exist)
                {
                    ViewBag.Error = "This company name already exists.";
                    return View(busCompanyViewModel);
                }

                var buscompanymodel = new BusCompany
                {
                    CompanyName = busCompanyViewModel.BusName
                };

                _context.Add(buscompanymodel);
                _context.SaveChanges();
                TempData["Success"] = "Bus Company has been added successfully.";

                return RedirectToAction("GetAllCompany", "BusCompany");
            }
            catch (Exception) {
                return RedirectToAction("ServerError", "Error");
            }
        }


        [HttpGet]
        public IActionResult Update(int id) {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login","Admin");
            }


            var buscompany=_context.BusCompanies.Find(id);

            if (buscompany == null)
            {
                return RedirectToAction("ServerError", "Error");
            }

            var updatebus = new UpdateBusCompanyViewModel
            {
                BusId=buscompany.BusCompanyId,
                BusName=buscompany.CompanyName
            };
           return View(updatebus);
        }

        [HttpPost]
        public IActionResult Update(UpdateBusCompanyViewModel updateBusCompany)
        {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login","Admin");
            }


            if (!ModelState.IsValid)
            {
                return View(updateBusCompany);
            }

            var buscompanymodel = _context.BusCompanies.Find(updateBusCompany.BusId);

            if (buscompanymodel == null) {
                return RedirectToAction("ServerError", "Error");
            }

            buscompanymodel.CompanyName = updateBusCompany.BusName;
            _context.SaveChanges();
            TempData["Success"] = "Bus Company has been update successfully.";
            return RedirectToAction("GetAllCompany", "BusCompany");
          
        }

    }
}
