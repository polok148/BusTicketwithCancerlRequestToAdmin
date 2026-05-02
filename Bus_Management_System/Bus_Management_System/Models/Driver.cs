using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    [Index(nameof(DriverEmail), IsUnique = true)]
    [Index(nameof(DriverPhone), IsUnique = true)]
    public class Driver
    {
        [Key]
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string DriverEmail { get; set; }
        public string DriverPhone { get; set; }

        public int DriverStatus { get; set; }

        public List<Trip> Trip { get; set; }
    }
}
