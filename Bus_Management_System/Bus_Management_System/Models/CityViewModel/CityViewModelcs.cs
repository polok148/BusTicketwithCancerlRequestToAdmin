using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Bus_Management_System.Models.CityViewModel
{
    public class CityViewModelcs
    {
        [BindNever]
        public int Id { get; set; }

        [Required(ErrorMessage = "City name is required")]

        [StringLength(50, MinimumLength = 2,
       ErrorMessage = "City name must be between 2 and 50 characters")]

        [RegularExpression(@"^[a-zA-Z\s']+$",
    ErrorMessage = "City name can contain only letters, spaces, and apostrophe (').")]
        public string CityName { get; set; }
    }
}
