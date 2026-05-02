using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.BusManagement
{
    public class SeatGeneationViewModel
    {
        [Required(ErrorMessage = "Bus is required")]
        [Range(1, int.MaxValue, ErrorMessage = "BusId must be greater than 0")]
        public int BusId { get; set; }

        [Required(ErrorMessage = "Bus Number is required")]
        [StringLength(20, ErrorMessage = "Bus Number cannot be more than 20 characters")]
        public string BusNumber { get; set; }

        [Required(ErrorMessage = "Columns per row is required")]
        [Range(2, 5, ErrorMessage = "Columns per row must be between 2 and 5")]
        public int ColumnPerRow { get; set; }
    }
}
