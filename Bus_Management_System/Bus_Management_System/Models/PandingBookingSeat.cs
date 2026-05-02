using Microsoft.EntityFrameworkCore.Migrations;

namespace Bus_Management_System.Models
{
    public class PandingBookingSeat
    {
        public int Id { get; set; } 
      

        public string TransactionId { get; set; }

        public int SeatId { get; set; }
        public string SeatName { get; set; }
    }
}
