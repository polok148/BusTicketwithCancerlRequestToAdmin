using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class BoardingPoint
    {
        [Key]
        public int BoardingPointId { get; set; }
        public string BoardingPointName { get; set; }

        //fk
        public int? TerminalId { get; set; }

        //navigation properties
        public Terminal? Terminal { get; set; }

       public List<TripBoardingPoint> TripBoardingPoint { get; set; }
    }
}
