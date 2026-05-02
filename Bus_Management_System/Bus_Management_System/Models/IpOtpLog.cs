using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class IpOtpLog
    {

        [Key]
        public int Id { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string OtpCode { get; set; }

        public int AttemptCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime ExpireAt { get; set; }

        public bool IsUsed { get; set; } = false;

        public string Status { get; set; }
        public DateTime? BlockedUntil { get; set; }
    }
}
