using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class VerifyOtpViewModel
    {
        [Required]
        public string OtpDigit1 { get; set; }

        [Required]
        public string OtpDigit2 { get; set; }

        [Required]
        public string OtpDigit3 { get; set; }

        [Required]
        public string OtpDigit4 { get; set; }

        [Required]
        public string OtpDigit5 { get; set; }

        [Required]
        public string OtpDigit6 { get; set; }

        public string FullOtp =>
            $"{OtpDigit1}{OtpDigit2}{OtpDigit3}{OtpDigit4}{OtpDigit5}{OtpDigit6}";
    }
}
