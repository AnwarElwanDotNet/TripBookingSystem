namespace TripBookingSystem;

public interface ICountry
{
    public List<CountryModel> GetAllCountries();
    public CountryModel EditById(int? id);
    public bool Save(CountryModel country);
    public bool DeleteById(int? id);
}
