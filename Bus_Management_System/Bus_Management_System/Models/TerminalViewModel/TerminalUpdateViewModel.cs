using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.TerminalViewModel
{
    public class TerminalUpdateViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Please select a city")]
        public int TerminalId { get; set; }


        [Range(1, int.MaxValue, ErrorMessage = "Please select a city")]
        public int CityId { get; set; }



        [Required(ErrorMessage = "Terminal name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Terminal name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Only letters and spaces allowed")]
        public string TerminalName { get; set; }


      
        public string? CirtyName { get; set; }


        public List<City>? Cities { get; set; }
    }
}
