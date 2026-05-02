using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class TripBoardingPoint
    {
        [Key]
        public int TripBoardingPointId { get; set; }

        //fk
        public int TripId { get; set; }
        public int BoardingPointId { get; set; }

        //navigation properties
        public Trip Trip { get; set; }
        public BoardingPoint BoardingPoint { get; set; }

        public TimeSpan BoardingTime { get; set; }

        public int Type {  get; set; }
    }
}
