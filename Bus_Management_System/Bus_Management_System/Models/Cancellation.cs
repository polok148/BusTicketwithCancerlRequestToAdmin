using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class Cancellation
    {
        [Key]
        public int CancellationId { get; set; }

        public decimal RefundAmount { get; set; }

        public DateTime CancellationDate { get; set; }

        // Foreign Key
        public int BookingId { get; set; }

        public Booking Booking { get; set; }
    }
}
