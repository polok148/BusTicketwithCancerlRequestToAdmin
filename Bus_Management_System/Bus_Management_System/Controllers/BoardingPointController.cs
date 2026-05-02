using Bus_Management_System.Models;
using Bus_Management_System.Models.TerminalViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers
{
    public class BoardingPointController : Controller
    {
        private DBConnection _context;
        public BoardingPointController() { 
             _context=new DBConnection();
        }


        [HttpGet]
        public IActionResult GetAllBoardingPoints(int? page)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            try
            {
                var allboardingpoint = _context.BoardingPoints
                    .Include(t=>t.Terminal)
                    .ToList();

                ViewBag.TotalBoardingpoint = allboardingpoint.Count;

                var pageNumber = page ?? 1; // if no page is specified, default to 1
                var pageSize = 5;
                var items = allboardingpoint; // your data source (e.g., from a database)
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

            try
            {
               BoardingPointViewModel allterminal = new BoardingPointViewModel();

                allterminal.Terminal = _context.Terminals.ToList();

                return View(allterminal);
            }
            catch (Exception) {
                return RedirectToAction("ServerError", "Error"); 
            }


          
        }


        [HttpPost]
        public IActionResult Create(BoardingPointViewModel boardingPointViewModel)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            try
            {
                boardingPointViewModel.Terminal = _context.Terminals.ToList();
                if (!ModelState.IsValid)
                {

                    return View(boardingPointViewModel);
                }


                var boardingpointmodel = new BoardingPoint
                {
                    BoardingPointName = boardingPointViewModel.BoardingPointname,
                    TerminalId= boardingPointViewModel.TerminalId
                };

                _context.Add(boardingpointmodel);
                _context.SaveChanges();
                TempData["Success"] = "The boarding point has been added successfully.";
                return RedirectToAction("GetAllBoardingPoints","BoardingPoint");

            }
            catch (Exception)
            {
                return RedirectToAction("ServerError", "Error");
            }
        }

        [HttpGet]
        public IActionResult Update(int id) {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            var stoppoint = _context.BoardingPoints
                .Where(b => b.BoardingPointId == id)
                .FirstOrDefault();

             var terminallist =_context.Terminals.ToList();

            if (stoppoint == null)
            {
                return RedirectToAction("ServerError", "Error");
            }

            var updateboardingpointviewmodel = new UpdateBoardingpointViewModel
            {
                BoardingpointId = stoppoint.BoardingPointId,
                TerminalId= stoppoint.TerminalId,
                BoardingPointname=stoppoint.BoardingPointName,
                Terminal=terminallist 

            };


           
            return View(updateboardingpointviewmodel);
        }

        [HttpPost]
       
        public IActionResult Update(UpdateBoardingpointViewModel updateBoardingpoint)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }


            if (!ModelState.IsValid)
            {
                var terminallist = _context.Terminals.ToList();
                if (terminallist == null) {
                    return RedirectToAction("ServerError", "Error");
                }
                updateBoardingpoint.Terminal = terminallist;
                return View(updateBoardingpoint);

            }
           
            var boardingpointmodel=_context.BoardingPoints.Find(updateBoardingpoint.BoardingpointId);
            if (boardingpointmodel == null) {
                return RedirectToAction("ServerError", "Error");
            }

            boardingpointmodel.BoardingPointName = updateBoardingpoint.BoardingPointname;
            boardingpointmodel.TerminalId = updateBoardingpoint.TerminalId;
            _context.SaveChanges();

            TempData["Success"] = "The stop point has been updaded successfully.";
            return RedirectToAction("GetAllBoardingPoints", "BoardingPoint");

        }

    }
}


//var options = new System.Text.Json.JsonSerializerOptions
//{
//    ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
//    WriteIndented = true
//};

//string json = System.Text.Json.JsonSerializer.Serialize(stoppoint, options);
//return Content(json, "application/json");
