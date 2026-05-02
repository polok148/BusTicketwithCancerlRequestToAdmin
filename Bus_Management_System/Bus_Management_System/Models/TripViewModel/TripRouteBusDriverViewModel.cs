using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.TripViewModel
{
    public class TripRouteBusDriverViewModel
    {
     
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Route")]
        public int RouteId { get; set; }

       
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Bus")]
        public int BusId { get; set; }

        
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Driver")]
        public int DriverId { get; set; }

        [Required(ErrorMessage = "Travel date is required")]
        [DataType(DataType.Date)]
       

        public DateOnly TravelDate { get; set; }

        [Required(ErrorMessage = "Departure time is required")]
        [DataType(DataType.Time)]
        public TimeSpan DeparetureTime { get; set; }

        [Required(ErrorMessage = "Arrival time is required")]
        [DataType(DataType.Time)]
        public TimeSpan ArrivalTime { get; set; }

        //[Required(ErrorMessage = "Fare amount is required")]
        [Range(1, 100000, ErrorMessage = "Fare must be greater than 0")]
        public decimal FareAmount { get; set; }

        [Range(1, 2, ErrorMessage = "Status must be Active or Inactive")]
        public int Status { get; set; }

      
        public List<Route>? Routes { get; set; }

      
        public List<Bus>? Buses { get; set; }
       
        public List<Driver>? Drivers { get; set; }
    }
}
