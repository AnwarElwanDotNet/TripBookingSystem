namespace TripBookingSystem;

public class VmHomePage
{
    public VmHomePage()
    {
        listExploreTopDestination = new List<ImageModel>();
        listTravelServices = new List<TripModel>();
        listLatestFromOurBlog = new List<ImageModel>();
    }
    public List<ImageModel> listExploreTopDestination;
    public List<TripModel> listTravelServices;
    public List<ImageModel> listLatestFromOurBlog;
}
