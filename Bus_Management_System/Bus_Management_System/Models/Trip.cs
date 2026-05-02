using Org.BouncyCastle.Asn1.Crmf;
using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class Trip
    {
        [Key]
        public int TripId { get; set; }

        [Required]
        public DateOnly TravelDate { get; set; }

        [Required]
        public TimeSpan DepartureTime { get; set; }

        [Required]
        public TimeSpan ArrivalTime { get; set; }

        public decimal FareAmount { get; set; }

        public int AvailableSeat {  get; set; }

        public int? Status { get; set; }


    

       // Foreign Keys
        public int BusId { get; set; }

        public int RouteId { get; set; }

        public int DriverId { get; set; }

      


        //Navigation Properties

        public Bus Bus { get; set; } 
        public Route Route { get; set; }
        public Driver Driver { get; set; }

        public List<Booking> Booking { get; set; }
       public List<TripBoardingPoint> TripBoardingPoint { get; set; }
       public List<TripSeat> HeldSeats { get; set; }

      public List<BookingSeat> BookingSeats { get; set; }

    }
}
