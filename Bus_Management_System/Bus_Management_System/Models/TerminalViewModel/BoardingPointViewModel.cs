using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.TerminalViewModel
{
    public class BoardingPointViewModel
    {

        [Required(ErrorMessage = "Boarding point name is required")]
        [StringLength(100, ErrorMessage = "Maximum 100 characters allowed")]
        public string BoardingPointname {  get; set; }
        
        public int? TerminalId {  get; set; }

        public List<Terminal>? Terminal { get; set; }
    }
}
