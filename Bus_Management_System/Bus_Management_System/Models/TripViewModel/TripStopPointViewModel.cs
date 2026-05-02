using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.TripViewModel
{
    public class TripStopPointViewModel
    {
        [Required(ErrorMessage = "Trip is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Trip")]
        public int TripId { get; set; }

        [Required(ErrorMessage = "Boarding point is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Boarding Point")]
        [Display(Name = "Boarding Point")]
        public int? BoardingPointId { get; set; }

        [Required(ErrorMessage = "Departure time is required")]
        [Display(Name = "Departure Time")]
        [DataType(DataType.Time)]
        public TimeSpan? DepartureTime { get; set; }

        [Required(ErrorMessage = "Type is required")]
        [Range(1, 2, ErrorMessage = "Type must be 0 or 1")]
        public int Type {  get; set; }

        public string? Source {  get; set; }
        public string? Destination { get; set; }

        public DateOnly? TravelDate {  get; set; }
       public TimeSpan? ArrivalTime { get; set; }

      public List<TripBoardingPoint>? TripBoardingPoints { get; set; }

        public List<BoardingPoint>? BoardingPoints { get; set;}

    }
}
