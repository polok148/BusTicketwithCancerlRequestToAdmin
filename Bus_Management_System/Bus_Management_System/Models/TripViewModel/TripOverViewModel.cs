using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.TripViewModel
{
    public class TripOverViewModel
    {
        
        public int TripId { get; set; }

        [Required]
        public string TravelDate { get; set; }

        [Required]
        public TimeSpan DepartureTime { get; set; }

        [Required]
        public TimeSpan ArrivalTime { get; set; }

        public decimal FareAmount { get; set; }

        public int AvailableSeat { get; set; }
        public int BusId { get; set; }

        public int RouteId { get; set; }

        public int DriverId { get; set; }

        public string BusNumber { get; set; }

        public string BusName { get; set; }

        public string Type { get; set; }

        public string SourceCity { get; set; }
        public string DestinationCity { get; set; }

        public string FullName { get; set; }
        public string DriverEmail { get; set; }
        public string DriverPhone { get; set; }

    }
}
