using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.DriverViewModel
{
    public class UpdateViewModel
    {
        [Required]
        public int DriverId {  get; set; }

        [Required(ErrorMessage = "Driver name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name can contain only letters and spaces")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(100)]
        public string DriverEmail { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(01[3-9]\d{8})$", ErrorMessage = "Enter a valid Bangladeshi phone number")]
        public string DriverPhone { get; set; }

        [Required(ErrorMessage = "Driver status is required")]
        [Range(0, 1, ErrorMessage = "Status must be (Inactive) or (Active)")]
        public int DriverStatus { get; set; }
    }
}
