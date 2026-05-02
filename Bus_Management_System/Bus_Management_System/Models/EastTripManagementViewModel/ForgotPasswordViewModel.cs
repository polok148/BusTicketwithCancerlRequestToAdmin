using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email formate.")]
        public string? Email { get; set; }
    }
}
