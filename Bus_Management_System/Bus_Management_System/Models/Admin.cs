using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    [Index(nameof(AdminEmail), IsUnique = true)]
    [Index(nameof(AdminPhone), IsUnique = true)]
    public class Admin
    {
        [Key]
        public int AdminId { get; set; }

        public string AdminName { get; set; }   
        public string AdminEmail { get; set; }
        public string Password { get; set; }
        public string AdminPhone { get; set; }

        public List<Trip> Trip { get; set; }

    }
}
