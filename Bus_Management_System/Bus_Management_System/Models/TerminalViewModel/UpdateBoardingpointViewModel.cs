using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.TerminalViewModel
{
    public class UpdateBoardingpointViewModel
    {
        [Required]
        public int BoardingpointId {  get; set; }


        [Required(ErrorMessage = "Stop point name is required")]
        [StringLength(100, ErrorMessage = "Maximum 100 characters allowed")]
        public string BoardingPointname { get; set; }

        public int? TerminalId { get; set; }

        public List<Terminal>? Terminal { get; set; }
    }
}
