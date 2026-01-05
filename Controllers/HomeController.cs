using Microsoft.AspNetCore.Mvc;
using TripBookingSystem;

namespace MyApp.Namespace
{
    public class HomeController : Controller
    {
        private readonly ITrip _ClsTrip;
        private readonly IImage _ClsImage;
        public HomeController(ITrip trip, IImage image)
        {
            _ClsTrip = trip;
            _ClsImage = image;
        }
        // GET: HomeController
        public ActionResult Index()
        {
            VmHomePage vmHomePage = new VmHomePage();
            vmHomePage.listExploreTopDestination = _ClsImage.GetAllImages();
            vmHomePage.listTravelServices = _ClsTrip.GetAllTrips().Take(3).ToList();
            vmHomePage.listLatestFromOurBlog = _ClsImage.GetAllImages().Take(3).ToList();
            return View(vmHomePage);
        }

        public ActionResult viewDetails(int? id)
        {
            if(id != null)
            {
                var getDetails = _ClsTrip.GetTripById(id);
                return View(getDetails);
            }

            return RedirectToAction("Index");
        }
        

    }
}
