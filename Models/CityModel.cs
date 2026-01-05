using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TripBookingSystem;

public class CityModel
{
    public CityModel()
    {
        TbTrips = new HashSet<TripModel>();
    }
        [Key]
    public int CityId { get; set; }
    [Required(ErrorMessage = "Please Enter CityName")]
    public string CityName { get; set; } = null!;
    public int CountryId { get; set; }
    [ValidateNever]
    public CountryModel? TbCountry { get; set; }
    [ValidateNever]
    public ICollection<TripModel> TbTrips { get; set; }
}
