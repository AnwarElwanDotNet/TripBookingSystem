using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TripBookingSystem;

public class CountryModel
{
    public CountryModel()
    {
        TbCities = new HashSet<CityModel>();
    }
        [Key]
    public int CountryId { get; set; }
    [Required(ErrorMessage ="Please Enter CountryName")]
    public string CountryName { get; set; } = null!;
    [ValidateNever]
    public ICollection<CityModel> TbCities { get; set; }
}
