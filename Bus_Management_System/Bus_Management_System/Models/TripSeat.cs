using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bus_Management_System.Models
{
    public class TripSeat
    {
        [Key]
        public int TripSeatId { get; set; }

        // 🔗 Foreign Key → Trip
        public int? TripId { get; set; }

        [ForeignKey("TripId")]
        public Trip Trip { get; set; }

        // 🔗 Foreign Key → Seat
        public int? SeatId { get; set; }

        [ForeignKey("SeatId")]
        public Seat Seat { get; set; }

        // 🔒 Seat temporarily held or not
        public bool IsHeld { get; set; } = false;

        // ⏳ When seat was held
        public DateTime? HoldTime { get; set; }

        // 👤 Who held the seat
        public int? HoldByUserId { get; set; }

        [ForeignKey("HoldByUserId")]
        public User HoldByUser { get; set; }
    }
}
