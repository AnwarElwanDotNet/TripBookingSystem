using Microsoft.AspNetCore.Mvc;
using TripBookingSystem;

namespace TripBookingSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CountryController : Controller
    {
        private readonly ICountry _ClsCountry;
        public CountryController(ICountry country)
        {
            _ClsCountry = country;
        }
        // GET: CountryController
        public ActionResult List()
        {
            return View(_ClsCountry.GetAllCountries());
        }

        public ActionResult Edit(int? id)
        {
            var Country = new CountryModel();
            if (id != null)
            {
                Country = _ClsCountry.EditById(id);
            }
            return View(Country);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(CountryModel country)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", country);
            }
            _ClsCountry.Save(country);
            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            if (id != null)
            {
                _ClsCountry.DeleteById(id);
            }
            return RedirectToAction("List");
        }

    }
}
