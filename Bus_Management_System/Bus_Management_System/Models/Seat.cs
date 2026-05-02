using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class Seat
    {
        [Key]
        public int SeatId { get; set; }
        public string SeatName { get; set; }
        public string RoweLetter { get; set; }
        public int ColumeNumber { get; set; }

        //fk
        public int BusId { get; set; }

        //navigation properties
        public Bus Bus { get; set; }

        public List<BookingSeat> BookingSeat { get; set; }

        public List<TripSeat> HeldSeats { get; set; }
    }
}
