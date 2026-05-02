using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.AdminViewModel
{
    public class AdminViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }

        public bool Remember { get; set; }
    }
}
