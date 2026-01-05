using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TripBookingSystem;

public class TripModel
{
    public TripModel()
    {
        TbBooking = new HashSet<BookingModel>();
        TbImage = new HashSet<ImageModel>();
    }
    [Key]
    public int TripId { get; set; }
    [Required(ErrorMessage = "Please Enter TripName")]
    public string TripName { get; set; } = null!;
    [Required(ErrorMessage = "Please Enter Description")]
    public string Description { get; set; } = null!;
    [Required(ErrorMessage = "Please Enter Price")]
    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100000")]
    [RegularExpression(@"^\d+(\.\d{1,2})?$", ErrorMessage = "Price can have max 2 decimal places")]

    public decimal Price { get; set; }

    public int CategoryId { get; set; }
    [ValidateNever]
    public CategoryModel? TbCategories { get; set; }
    public int CityId { get; set; }
    [ValidateNever]
    public CityModel? TbCities { get; set; }
    [ValidateNever]
    public ICollection<BookingModel> TbBooking { get; set; }
    [ValidateNever]
    public ICollection<ImageModel> TbImage { get; set; }

}
