using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.EastTripManagementViewModel
{
    public class cityListViewModel
    {
        public List<string>? cityList { get; set; }

        [Required(ErrorMessage = "Please select departure city.")]
        public string from { get; set; }

        [Required(ErrorMessage = "Please select destination city.")]
        public string to { get; set; }

        [Required(ErrorMessage = "Please select departure city.")]
        public DateOnly? TravelDate { get; set; }

        public List<RecentSearchViewModel>? recentSearches { get; set; }
    }
}
