using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class TripInfoViewModel
    {
        [Required]
        public int TripId { get; set; }

       
        public string? BusName { get; set; }

        public string? BusNumber { get; set; }

        public string? BusType { get; set; }

        public string? SourceCity { get; set; }

        public string? DestinationCity { get; set; }

        public string? TravelDate { get; set; }

        public string? DepartureTime { get; set; }

        public string? ArrivalTime { get; set; }

        public decimal? fareAmount { get; set; }


        [Required]
        [MinLength(2)]
        [RegularExpression(@"^[A-Za-z ]+$")]
        public string fullName { get; set; }
        [Required]
        [EmailAddress()]
        public string userEmail { get; set; }

        [Required]
        [Phone]
        [RegularExpression(@"^(01[3-9]\d{8}|\+8801[3-9]\d{8})$")]
        public string userPhone { get; set; }

        [Required]
        public string SelectedBoardingPoint { get; set; }

        public decimal? totalSeat { get; set; } 

        public PassengerTripInfoViewModel? PassengerTripInfoViewModel { get; set; }

        public List<TripBoardingPointViewModel>? TripBoardingPoints { get; set; }
    }
}
