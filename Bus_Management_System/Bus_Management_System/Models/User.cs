using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    [Index(nameof(UserEmail), IsUnique = true)]
    [Index(nameof(UserPhone), IsUnique = true)]
    public class User
    {
        [Key]
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string UserEmail { get; set; }
        public string Password { get; set; }
        public string UserPhone { get; set; }

        //Navigation property

        public List<Booking> Bookings { get; set; }

        public List<TripSeat> HeldSeats { get; set; }
    }
}
