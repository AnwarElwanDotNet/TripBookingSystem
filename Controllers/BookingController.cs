using Microsoft.AspNetCore.Mvc;
using TripBookingSystem;

namespace MyApp.Namespace
{
    public class BookingController : Controller
    {
        // GET: BookingController
        private readonly IBooking _ClsBooking;
        public BookingController(IBooking booking)
        {
            _ClsBooking = booking;
        }
        [HttpPost]
        public ActionResult Save(BookingModel booking)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Please fill all required fields correctly.";
                return View("viewDetails", booking);
            }
            _ClsBooking.SaveBooking(booking);
            return RedirectToAction("Index", "Home");

        }

    }
}
