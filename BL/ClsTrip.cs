
using Microsoft.EntityFrameworkCore;

namespace TripBookingSystem;

public class ClsTrip : ITrip
{
    private readonly TripBookingDBContext _Context;
    public ClsTrip(TripBookingDBContext context)
    {
        _Context = context;
    }
    public bool DeleteById(int? id)
    {
        try
        {
            var deleteTrip = _Context.TbTrips.FirstOrDefault(a => a.TripId == id);
            if (deleteTrip == null)
            {
                return false;
            }
            _Context.TbTrips.Remove(deleteTrip);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public TripModel EditById(int? id)
    {
        try
        {
            var editTrip = _Context.TbTrips.FirstOrDefault(a => a.TripId == id);
            if (editTrip == null)
            {
                return new TripModel();
            }

            return editTrip;
        }
        catch
        {
            return new TripModel();
        }
    }

    public List<TripModel> GetAllTrips()
    {
        try
        {
            var Trips = _Context.TbTrips.Include(c => c.TbCategories).Include(a => a.TbImage)
            .Include(c => c.TbCities).ToList();
            return Trips;
        }
        catch
        {
            return new List<TripModel>();
        }
    }

    public TripModel GetTripById(int? id)
    {
        try
        {
            var trip = _Context.TbTrips.Include(t => t.TbCategories).Include(t => t.TbImage)
            .Include(t => t.TbCities).
            FirstOrDefault(t => t.TripId == id);
            return trip;
        }
        catch
        {
            return new TripModel();
        }
    }


    public bool Save(TripModel trip)
    {
        try
        {
            if (trip.TripId == 0)
            {
                _Context.TbTrips.Add(trip);
            }
            else
            {
                var editTrip = _Context.TbTrips.FirstOrDefault(a => a.TripId == trip.TripId);
                if (editTrip == null)
                {
                    return false;
                }
                editTrip.TripName = trip.TripName;
                editTrip.Description = trip.Description;
                editTrip.Price = trip.Price;
                editTrip.CategoryId = trip.CategoryId;
                editTrip.CityId = trip.CityId;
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
