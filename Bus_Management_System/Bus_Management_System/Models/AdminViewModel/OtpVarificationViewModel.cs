using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.AdminViewModel
{
    public class OtpVarificationViewModel
    {
        //[Required(ErrorMessage = "Email is required")]
        public string Digit1 { get; set; }
       public string Digit2 { get; set; }
        public string Digit3 { get; set; }
        public string Digit4 { get; set; }



    }
}
