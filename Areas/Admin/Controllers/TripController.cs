using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TripBookingSystem;

namespace TripBookingSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TripController : Controller
    {
        // GET: TripController
        private readonly ITrip _ClsTrip;
        private readonly ICategory _ClsCategory;
        private readonly ICity _ClsCity;
        public TripController(ITrip trip, ICategory category, ICity city)
        {
            _ClsTrip = trip;
            _ClsCategory = category;
            _ClsCity = city;
        }
        public ActionResult List()
        {
            return View(_ClsTrip.GetAllTrips());
        }

        public ActionResult Edit(int? id)
        {
            var trip = new TripModel();
            if (id != null)
            {
                trip = _ClsTrip.EditById(id);
            }
            ViewBag.listCategory = new
            SelectList(_ClsCategory.GetAllCategories(), "CategoryId", "CategoryName");
            ViewBag.listCity = new SelectList(_ClsCity.GetAllCities(), "CityId", "CityName");
            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(TripModel trip)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.listCategory = new
          SelectList(_ClsCategory.GetAllCategories(), "CategoryId", "CategoryName");
                ViewBag.listCity = new SelectList(_ClsCity.GetAllCities(), "CityId", "CityName");
                return View("Edit", trip);
            }
            _ClsTrip.Save(trip);
            return RedirectToAction("List");
        }


        public ActionResult Delete(int? id)
        {
            if (id != null)
            {
                _ClsTrip.DeleteById(id);
            }

            return RedirectToAction("List");
        }


    }
}
