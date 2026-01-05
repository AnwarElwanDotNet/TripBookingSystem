using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TripBookingSystem;

namespace TripBookingSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CityController : Controller
    {
        // GET: CityController
        private readonly ICity _ClsCity;
        private readonly ICountry _ClsCountries;
        public CityController(ICity city, ICountry country)
        {
            _ClsCity = city;
            _ClsCountries = country;
        }
        public ActionResult List()
        {
            return View(_ClsCity.GetAllCities());
        }

        public ActionResult Edit(int? id)
        {
            var City = new CityModel();
            if (id != null)
            {
                City = _ClsCity.EditById(id);
            }
            ViewBag.listCountries =
            new SelectList(_ClsCountries.GetAllCountries(), "CountryId", "CountryName");
            return View(City);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(CityModel cityModel)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.listCountries =
            new SelectList(_ClsCountries.GetAllCountries(), "CountryId", "CountryName");
                return View("Edit", cityModel);
            }
            _ClsCity.Save(cityModel);
            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            if (id != null)
            {
                _ClsCity.DeleteById(id);
            }

            return RedirectToAction("List");
        }


    }
}
