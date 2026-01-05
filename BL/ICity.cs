namespace TripBookingSystem;

public interface ICity
{
    public List<CityModel> GetAllCities();
    public CityModel EditById(int? id);
    public bool Save(CityModel city);
    public bool DeleteById(int? id);
}
