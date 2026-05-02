using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.RouteViewModel
{
    public class UpdateViewModel
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a source city.")]
        public int RouteId {  get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a source city.")]
        public int SourceCityId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a destination city.")]
        public int DestinationCityId { get; set; }

        [Range(0, 1, ErrorMessage = "Please select Route status.")]
        public int RouteStatus { get; set; } = -1;

        public List<City>? Cities { get; set; }
    }
}
