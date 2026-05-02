using Microsoft.AspNetCore.Mvc;

namespace Bus_Management_System.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult ServerError()
        {
            return View();
        }
    }
}
