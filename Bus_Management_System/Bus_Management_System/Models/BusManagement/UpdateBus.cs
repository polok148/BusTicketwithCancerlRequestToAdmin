using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.BusManagement
{
    public class UpdateBus
    {
        [Required]
        public int BusId {  get; set; } 

        [Required(ErrorMessage = "Bus Number is required")]
        [StringLength(20, ErrorMessage = "Bus Number cannot be more than 20 characters")]
        public string BusNumber { get; set; }

       
        [Range(0, 1, ErrorMessage = "Status must be AC or Non AC")]
        public int Type { get; set; }



        [Range(10, 100, ErrorMessage = "Capacity must be between 10 and 100")]

        [Required(ErrorMessage = "Bus Name is required")]
        public string Capacity { get; set; } 

       
        [Range(0, 1, ErrorMessage = "Status must be  (Inactive) or  (Active)")]

        public int Status { get; set; } // 1 = Active, 0 = Inactive


        [Range(1, int.MaxValue, ErrorMessage = "Bus Name is required")]

        public int BusCompanyId { get; set; }

        public List<BusCompany>? busCompanies { get; set; }
    }
}
