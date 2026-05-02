using Bus_Management_System.Models;
using Bus_Management_System.Models.UserViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace Bus_Management_System.Controllers.UserManagement
{
    public class UserController : Controller
    {
        private DBConnection _Context;
        public UserController() { 

           _Context = new DBConnection();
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
        public IActionResult GetAllUsers(int? page)
        {

            if (IsAdminlogined())
            {
                return RedirectToAction("login", "Admin");
            }

            var users = _Context.Users
                 .Select(u => new UsersViewmodel
                 {
                     UserId=u.UserId,
                     FullName=u.FullName,
                     UserEmail=u.UserEmail,
                     UserPhone=u.UserPhone,
                    
                 })
                .ToList();


            //if (users.Any())
            //{
            //    var options = new System.Text.Json.JsonSerializerOptions
            //    {
            //        ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve,
            //        WriteIndented = true
            //    };

            //    string json = System.Text.Json.JsonSerializer.Serialize(users, options);
            //    return Content(json, "application/json");
            //}


            var pageNumber = page ?? 1; // if no page is specified, default to 1
            var pageSize = 5;
            var items = users; // your data source (e.g., from a database)
            var pagedList = items.ToPagedList(pageNumber, pageSize);

            return View(pagedList);
        }


    }
}
