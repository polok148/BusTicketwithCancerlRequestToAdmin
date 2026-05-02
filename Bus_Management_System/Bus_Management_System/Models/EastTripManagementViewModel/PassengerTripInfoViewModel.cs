using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class PassengerTripInfoViewModel
    {
       
        public int TripId { get; set; }

      
        public List<Seat> Seats { get; set; }
    }
}
