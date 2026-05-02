using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models
{
    public class Route
    {
        [Key]
        public int RouteId { get; set; }


        //fk
        public int SourceCityId { get; set; }
        public int DestinationCityId { get; set; }

        //navigation properties
        public City SourceCity { get; set; }
        public City DestinationCity { get; set; }

        public List<Trip> Trip { get; set; }

        public int RouteStatus { get; set; }

  }
}
