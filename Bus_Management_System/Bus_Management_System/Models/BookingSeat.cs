using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class BookingSeat
    {

        [Key]
        public int BookingSeatId { get; set; }

       // Foreign Keys
        public int BookingId { get; set; }
        public int SeatId { get; set; }

        public int TripId { get; set; }

        //Navigation Properties

        public Booking Booking { get; set; }
        public Seat Seat { get; set; }

        public Trip Trip { get; set; }

    }
}
