
using Microsoft.EntityFrameworkCore;

namespace TripBookingSystem;

public class ClsCity : ICity
{
    private readonly TripBookingDBContext _Context;
    public ClsCity(TripBookingDBContext context)
    {
        _Context = context;
    }
    public bool DeleteById(int? id)
    {
        try
        {
            var deleteCity = _Context.TbCities.FirstOrDefault(a => a.CityId == id);
            if (deleteCity == null)
            {
                return false;
            }
            _Context.TbCities.Remove(deleteCity);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public CityModel EditById(int? id)
    {
        try
        {
            var editCity = _Context.TbCities.FirstOrDefault(a => a.CityId == id);
            if (editCity == null)
            {
                return new CityModel();
            }
            return editCity;
        }
        catch
        {
            return new CityModel();
        }

    }

    public List<CityModel> GetAllCities()
    {
        try
        {
            var Cities = _Context.TbCities.Include(a => a.TbCountry).ToList();
            return Cities;
        }
        catch
        {
            return new List<CityModel>();
        }
    }

    public bool Save(CityModel city)
    {
        try
        {
            if (city.CityId == 0)
            {

                _Context.TbCities.Add(city);
            }
            else
            {
                var editCity = _Context.TbCities.FirstOrDefault(a => a.CityId == city.CityId);
                if (editCity == null)
                {
                    return false;
                }
                editCity.CityName = city.CityName;
                editCity.CountryId = city.CountryId;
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
