using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TripBookingSystem;

public class BookingModel
{
    [Key]
    public int BookingId { get; set; }
    [Required(ErrorMessage = "Please Enter UserName")]
    public string UserName { get; set; } = null!;
    [Required(ErrorMessage = "Please Enter Email")]
    [EmailAddress(ErrorMessage = "Please Enter a Valid Email")]
    public string Email { get; set; } = null!;
    [Required(ErrorMessage = "Please Enter PhoneNumber")]
    [Phone(ErrorMessage = "Please Enter a Valid Phone Number")]
    public string PhoneNumber { get; set; } = null!;
    [Required(ErrorMessage = "Please Enter NumberOfPeople")]
    public int NumberOfPeople { get; set; }
    [ValidateNever]
    public DateTime? BookingDate { get; set; }
    [Required(ErrorMessage = "Please Enter TripDate")]
    public DateTime TripDate { get; set; }
    [ValidateNever]
    public string? Notes { get; set; }
    public int TripId { get; set; }
    [ValidateNever]
    public TripModel? TbTrips { get; set; }

}
