using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.BusManagement
{
    public class UpdateBusCompanyViewModel
    {
        [Required]
        public int BusId {  get; set; }

        [Required(ErrorMessage = "Bus name is required.")]
        [RegularExpression(@"^(?=.*[a-zA-Z])[a-zA-Z0-9\s\.'-]+$",
          ErrorMessage = "Bus name must contain at least one letter and can contain numbers, spaces, apostrophe ('), dot (.) and dash (-).")]
        [StringLength(100, ErrorMessage = "Bus name cannot exceed 100 characters.")]
        public string BusName { get; set; }
    }
}
