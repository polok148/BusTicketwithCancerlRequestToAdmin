using Bus_Management_System.Models;
using Bus_Management_System.Models.CityViewModel;
using Bus_Management_System.Models.TerminalViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers
{
    public class TerminalController : Controller
    {
        private DBConnection _context;
        public TerminalController() {

            _context = new DBConnection();
        }


        [HttpGet]
        public IActionResult GetAllTerminal(int? page)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

           
            try
            {
                List<City> terminals = new List<City>();

                terminals = _context.Cities.Include(c => c.Terminal).ToList();
                 ViewBag.TotalTerminal = _context.Terminals.Count();


                var pageNumber = page ?? 1; // if no page is specified, default to 1
                var pageSize = 5;
                var items = terminals; // your data source (e.g., from a database)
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

            TerminalViewModel terminal = new TerminalViewModel();
            try
            {
                terminal.Cities = _context.Cities.ToList();
            }
            catch (Exception) {
                return RedirectToAction("ServerError","Error");
            }
            return View(terminal);
        }

        [HttpPost]
        public IActionResult Create(TerminalViewModel terminalView)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            if (!ModelState.IsValid)
            {
                terminalView.Cities = _context.Cities.ToList();
                
                return View(terminalView);
            }

            try
            {
                bool is_City_Exist = _context.Cities.Any(c => c.CityId == terminalView.CityId);

                if (!is_City_Exist)
                {
                    ViewBag.Error = "Please select a valid city."; 
                    terminalView.Cities = _context.Cities.ToList();
                    return View(terminalView);

                }

                Terminal terminalmodel = new Terminal
                {
                    TerminalName = terminalView.TerminalName,
                    CityId = terminalView.CityId
                };

                _context.Add(terminalmodel);
                _context.SaveChanges();

                TempData["Success"] = "The Terminal has been added successfully.";
                return RedirectToAction("GetAllTerminal","Terminal");
            }
            catch (Exception) {
                return RedirectToAction("ServerError", "Error"); ;
            }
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

                var terminal = _context.Terminals.Where(t => t.TerminalId == Id)
                    .Include(t => t.City).FirstOrDefault();
                    
                   
                if (terminal == null)
                {
                    return RedirectToAction("ServerError", "Error");
                }

                var allcities=_context.Cities.ToList();

                var terminaupdatemodel = new TerminalUpdateViewModel
                {
                    TerminalName = terminal.TerminalName,
                    TerminalId =terminal.TerminalId,
                     
                     CityId=terminal.City.CityId,
                    Cities = allcities

                };

              

            
                return View(terminaupdatemodel);

            }
            catch (Exception)
            {

                return RedirectToAction("ServerError", "Error");
            }
        }


        [HttpPost]
        public IActionResult Update(TerminalUpdateViewModel updateViewModel)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }


            //var options = new System.Text.Json.JsonSerializerOptions
            //{
            //    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
            //    WriteIndented = true
            //};

            //string json = System.Text.Json.JsonSerializer.Serialize(updateViewModel, options);
            //return Content(json, "application/json");

            try
            {
                if (!ModelState.IsValid)
                {
                    var allcities = _context.Cities.ToList();
                    updateViewModel.Cities = allcities;

                    return View(updateViewModel);
                }

                var terminal = _context.Terminals.Find(updateViewModel.TerminalId);

                if (terminal == null)
                {
                    return RedirectToAction("ServerError", "Error");
                }

                terminal.TerminalName = updateViewModel.TerminalName;
                terminal.CityId=updateViewModel.CityId;
                _context.SaveChanges();

                TempData["Success"] = "The Terminal has been updated successfully.";
                return RedirectToAction("GetAllTerminal","Terminal");

            }
            catch (Exception)
            {

                return RedirectToAction("ServerError", "Error");
            }



        }

    }
}
