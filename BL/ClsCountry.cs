
namespace TripBookingSystem;

public class ClsCountry : ICountry
{
    private readonly TripBookingDBContext _Context;
    public ClsCountry(TripBookingDBContext context)
    {
        _Context = context;
    }
    public bool DeleteById(int? id)
    {
        try
        {
            var deleteCountry = _Context.TbCountries.FirstOrDefault(a => a.CountryId == id);
            _Context.TbCountries.Remove(deleteCountry);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public CountryModel EditById(int? id)
    {
        try
        {
            var editCountry = _Context.TbCountries.FirstOrDefault(a => a.CountryId == id);
            if (editCountry == null)
            {
                return new CountryModel();
            }
            return editCountry;
        }
        catch
        {
            return new CountryModel();
        }
    }

    public List<CountryModel> GetAllCountries()
    {
        try
        {
            var Countries = _Context.TbCountries.ToList();
            return Countries;
        }
        catch
        {
            return new List<CountryModel>();
        }
    }

    public bool Save(CountryModel country)
    {
        try
        {
            if (country.CountryId == 0)
            {
                _Context.TbCountries.Add(country);
            }
            else
            {
                var editCountry = _Context.TbCountries.FirstOrDefault(a => a.CountryId == country.CountryId);
                if (editCountry == null)
                {
                    return false;
                }
                editCountry.CountryName = country.CountryName;
            }

            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }
}
