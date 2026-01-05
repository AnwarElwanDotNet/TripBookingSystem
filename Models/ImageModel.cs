using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TripBookingSystem;

public class ImageModel
{
    [Key]
    public int ImageId { get; set; }
    public string ImageName { get; set; } = null!;
    public int TripId { get; set; }
    [ValidateNever]
    public TripModel? TbTrip { get; set; }
}
