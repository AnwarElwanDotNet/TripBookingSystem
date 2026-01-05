namespace TripBookingSystem;

public class ClsBooking : IBooking
{
    private readonly TripBookingDBContext _Context;
    public ClsBooking(TripBookingDBContext context)
    {
        _Context = context;
    }
    public bool SaveBooking(BookingModel booking)
    {
        try
        {
            booking.BookingDate = DateTime.Now;
            booking.Notes = "Have a nice trip";
            _Context.TbBookings.Add(booking);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
