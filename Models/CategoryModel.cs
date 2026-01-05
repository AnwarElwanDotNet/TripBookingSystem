using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TripBookingSystem;

public class CategoryModel
{
    public CategoryModel()
    {
        TbTrips = new HashSet<TripModel>();
    }
        [Key]
    public int CategoryId { get; set; }
    [Required(ErrorMessage = "Please Enter CategoryName")]
    public string CategoryName { get; set; } = null!;
    [ValidateNever]
    public ICollection<TripModel> TbTrips { get; set; }
}
