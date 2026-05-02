using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class Terminal
    {
        [Key]
        public int TerminalId {get; set;}
        public string TerminalName {get; set;}

        // Foreign Keys
        public int CityId { get; set; }

        //navigation properties

        public City City { get; set; }

        public List<BoardingPoint> BoardingPoints { get; set; }
    }
}
