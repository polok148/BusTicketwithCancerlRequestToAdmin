using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.TicketsBookingViewModel
{
    public class TicketsViewModel
    {
        //user
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string UserEmail { get; set; }
        public string Password { get; set; }
        public string UserPhone { get; set; }

        //Booking 
        public int BookingId { get; set; }

        public string Status { get; set; }

        public DateTime BookingDate { get; set; }

        public int TotalAmount { get; set; }

        //Trip
        [Required]
        public DateOnly TravelDate { get; set; }

        public string TransactionId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public string? RefundStatus { get; set; }

        //public TimeSpan DepartureTime { get; set; }

        //public TimeSpan ArrivalTime { get; set; }

        //bus
        public string BusNumber { get; set; }

        //City
        public string From { get; set; }
        public string To { get; set; }

        public string Seats {  get; set; }
    }
}
