using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.AdminViewModel
{
    public class ForgatePasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email {  get; set; }
    }
}
