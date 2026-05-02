using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "First Name is required")]
        [MinLength(2, ErrorMessage = "First Name must be at least 2 characters")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "First Name must contain only letters")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last Name is required")]
        [MinLength(2, ErrorMessage = "Last Name must be at least 2 characters")]
        [RegularExpression(@"^[A-Za-z ]+$", ErrorMessage = "Last Name must contain only letters")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required")]
        [RegularExpression(@"^(01[3-9]\d{8}|\+8801[3-9]\d{8})$", ErrorMessage = "Mobile format should be 01XXXXXXXXX or +8801XXXXXXXXX")]
        public string Mobile { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
        [RegularExpression(@"^(?=.*\d).{8,}$", ErrorMessage = "Password must contain at least 1 number")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm Password is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Password and Confirm Password do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
