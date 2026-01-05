namespace TripBookingSystem;

public interface ITrip
{
    public List<TripModel> GetAllTrips();
    public TripModel EditById(int? id);
    public bool Save(TripModel trip);
    public bool DeleteById(int? id);
    public TripModel GetTripById(int? id);
}
