using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string userEmail { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*\d).{8,}$", ErrorMessage = "Password must contain at least 1 number")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long")]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }
}
