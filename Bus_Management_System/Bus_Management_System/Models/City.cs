using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class City
    {
        [Key]
        public int CityId { get; set; }
        public string CityName { get; set; }

        //navigation properties
        public List<Terminal> Terminal { get; set; }
        public List<Route> SourceRoutes { get; set; }
        public List<Route> DestinationRoutes { get; set; }

    }
}
