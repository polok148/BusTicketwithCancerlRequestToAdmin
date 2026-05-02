using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bus_Management_System.Models.BusManagement
{
    public class BusViewModel
    {


     

        [Required(ErrorMessage = "Bus Number is required")]
        [StringLength(20, ErrorMessage = "Bus Number cannot be more than 20 characters")]
      
        public string BusNumber { get; set; }

        [Required(ErrorMessage = "Bus Type is required")]
        [RegularExpression("0|1", ErrorMessage = "Bus Type must be Ac or Non Ac")]
        public string Type { get; set; } 

        [Required(ErrorMessage = "Capacity is required")]
        [RegularExpression("^(10|[1-9][0-9]|100)$", ErrorMessage = "Capacity must be between 10 and 100")]

        public string Capacity { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [RegularExpression("0|1", ErrorMessage = "Status must be (Inactive) or (Active)")]

        public string Status { get; set; } // 1 = Active, 0 = Inactive

        [Required(ErrorMessage = "Bus Company is required")]
        
        
        public string BusCompanyId { get; set; }

        public List<BusCompany>? busCompanies { get; set; }


    }
}
