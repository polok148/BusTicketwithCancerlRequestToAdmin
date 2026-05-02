using Bus_Management_System.Models;
using Bus_Management_System.Models.BusManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers.BusCompanyManagement
{
    public class BusController : Controller
    {
        public DBConnection _context;

        public BusController()
        {
            _context = new DBConnection();
        }


      

        [HttpGet]
        public IActionResult GetAllBuses(int? page)
        {
            try
            {
                if (Request.Cookies["Admin_Email"] == null)
                {
                    return RedirectToAction("login", "Admin");
                }

                var allbuses=_context.BusCompanies
                      .Include(b=>b.Buse)
                      .ToList();
                ViewBag.TotalBuses = _context.Buses.Count();

                var pageNumber = page ?? 1; // if no page is specified, default to 1
                var pageSize = 5;
                var items = allbuses; // your data source (e.g., from a database)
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

           
            try
            {

                if (Request.Cookies["Admin_Email"] == null)
                {
                    return RedirectToAction("login", "Admin");
                }

                var busviewmodel=new BusViewModel();

                busviewmodel.busCompanies=_context.BusCompanies.ToList();

                return View(busviewmodel);
            }
            catch (Exception) { 

            return RedirectToAction("ServerError", "Error");
            }

           
        }


        [HttpPost]
        
        public IActionResult Create(BusViewModel busViewModel)
        {
            if (!ModelState.IsValid) { 

                return View(busViewModel);
            }

            try
            {
                if (Request.Cookies["Admin_Email"] == null)
                {
                    return RedirectToAction("login", "Admin");
                }

                bool is_Bus_Exist=_context.Buses.Any(b=>b.BusNumber.ToLower()==busViewModel.BusNumber);

                if (is_Bus_Exist) {
                    var busviewmodel = new BusViewModel();

                    busviewmodel.busCompanies = _context.BusCompanies.ToList();
                    ViewBag.Error="Bus Number already exists!";
                    return View(busViewModel);
                }

              var busmodel = new Bus
                {
                    BusCompanyId=int.Parse(busViewModel.BusCompanyId),
                    BusNumber=busViewModel.BusNumber,
                    Capacity= int.Parse(busViewModel.Capacity),
                    Status= int.Parse(busViewModel.Status),

                };

                if (int.Parse(busViewModel.Type) == 1)
                {
                    busmodel.Type ="AC";
                }
                else
                {
                    busmodel.Type ="Non AC";
                }

                _context.Add(busmodel);
                _context.SaveChanges();
                TempData["Success"] = "The Bus has been added successfully.";
                return RedirectToAction("GetAllBuses", "Bus");
            }
            catch (Exception) {

               return RedirectToAction("ServerError", "Error");
            }
            
        }



        //function to seat generate
        [HttpGet]
        public IActionResult GenerateSeat(int busId, string busNumber)
        {
            try
            {
                if (Request.Cookies["Admin_Email"] == null)
                {
                    return RedirectToAction("login", "Admin");
                }

                var seatviewmodel = new SeatGeneationViewModel
                {
                    BusId = busId,
                    BusNumber = busNumber
                };

                var is_seatExist = _context.Seats.Any(s => s.BusId == busId);
                ViewBag.Is_Seat_Exist = is_seatExist;
                if (is_seatExist)
                {
                    
                    ViewBag.SeatGenerated = "Seats have been generated for the selected bus.";
                   
                   
                }

                return View(seatviewmodel);
            }
            catch (Exception) {

                return RedirectToAction("ServerError", "Error");
            }
           
        }

        [HttpPost]
        public IActionResult GenerateSeat(SeatGeneationViewModel geneationViewModel)
        {
            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }


            if (!ModelState.IsValid) {
                var is_seatExist = _context.Seats.Any(s => s.BusId == geneationViewModel.BusId);
                ViewBag.Is_Seat_Exist = is_seatExist;
                return View(geneationViewModel);
            }

            try
            {
                var is_busexist = _context.Buses
            .Any(b => b.BusId == geneationViewModel.BusId && b.BusNumber == geneationViewModel.BusNumber);

                if (!is_busexist)
                {

                    ViewBag.Error = "Selected bus does not exist.";
                    return View(geneationViewModel);

                }

                var is_seatExist = _context.Seats.Any(s => s.BusId == geneationViewModel.BusId);
                if (is_seatExist)
                {
                    ViewBag.Error = "Seats have been generated for the selected bus.";
                    return View(geneationViewModel);
                }



                List<Seat> seats = new List<Seat>();
                var seatcapacity = _context.Buses
                    .Where(b => b.BusId == geneationViewModel.BusId)
                    .Select(b => b.Capacity)
                    .FirstOrDefault();



                int row = seatcapacity / geneationViewModel.ColumnPerRow;

                for (int i = 0; i < row; i++)
                {
                    char rowletter = (char)('A' + i);
                    for (int j = 1; j <= geneationViewModel.ColumnPerRow; j++)
                    {
                        Seat seat = new Seat
                        {
                            BusId = geneationViewModel.BusId,
                            SeatName = rowletter.ToString() + j,
                            ColumeNumber = j,
                            RoweLetter = rowletter.ToString()

                        };

                        seats.Add(seat);

                    }
                }
                _context.AddRange(seats);
                _context.SaveChanges();
                TempData["Success"] = "Seat of the bus " + geneationViewModel.BusNumber + " has been added successfully.";
                return RedirectToAction("GetAllBuses", "Bus");
            }
            catch (Exception) {

                return RedirectToAction("ServerError", "Error");
            }

        }


        [HttpGet]
        public IActionResult GetAllSeats(int id)
        {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }


            var seatList = _context.Seats.Where(s => s.BusId == id).ToList();

            var seatsviewmodel = new GetAllSeatViewModel
            {
                Seats = seatList,
                Totalseat=seatList.Count
            };

            return View(seatsviewmodel);
        }




        [HttpGet]
        public IActionResult Update(int id)
        {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            var bus=_context.Buses.Find(id);

            if (bus == null)
            {
                return RedirectToAction("ServerError", "Error");
            }

            var busCompanyList = _context.BusCompanies.ToList();

          

            var updateBus = new UpdateBus
            {
                BusId=bus.BusId,
                BusCompanyId=bus.BusCompanyId,
                BusNumber=bus.BusNumber,
                
                Capacity=bus.Capacity.ToString(),
                Status=bus.Status,
                busCompanies=busCompanyList
            };

            if (bus.Type.ToLower() == "ac")
            {
                updateBus.Type = 1;
            }
            else
            {
                updateBus.Type = 0;
            }

            return View(updateBus);  

        }


        [HttpPost]
        public IActionResult Update(UpdateBus updateBus)
        {

            if (Request.Cookies["Admin_Email"] == null)
            {
                return RedirectToAction("login", "Admin");
            }

            if (!ModelState.IsValid) {

                var busCompanyList = _context.BusCompanies.ToList();

                updateBus.busCompanies = busCompanyList;
                return View(updateBus);
            }

            var busmodel=_context.Buses.Find(updateBus.BusId);

            if (busmodel == null) {

                return RedirectToAction("ServerError", "Error");
            }




            var exists = _context.Buses
      .Any(b => b.BusNumber.ToLower() == updateBus.BusNumber.ToLower()
             && b.BusId != updateBus.BusId);

            if (exists)
            {
                var busCompanyList = _context.BusCompanies.ToList();

                updateBus.busCompanies = busCompanyList;
                ViewBag.Error = "Bus Number already exists!";
                return View(updateBus);
            }

            busmodel.BusNumber=updateBus.BusNumber;
            busmodel.BusCompanyId=updateBus.BusCompanyId;
            busmodel.Capacity=int.Parse(updateBus.Capacity);
            busmodel.Status=updateBus.Status;

            if (updateBus.Type == 1) {
                busmodel.Type = "AC";
            }
            else
            {
                busmodel.Type = "Non AC";
            }

            _context.SaveChanges();

            TempData["Success"] = "The Bus has been updated successfully.";
            return RedirectToAction("GetAllBuses", "Bus");

          
        }
    }
}
