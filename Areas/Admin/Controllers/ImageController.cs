using LapShop;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TripBookingSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ImageController : Controller
    {
        private readonly IImage _ClsImages;
        private readonly ITrip _ClsTrips;

        public ImageController(IImage image, ITrip trip)
        {
            _ClsImages = image;
            _ClsTrips = trip;
        }

        public ActionResult List()
        {
            return View(_ClsImages.GetAllImages());
        }

        public ActionResult Edit(int? id)
        {
            var img = new ImageModel();
            if (id != null)
            {
                img = _ClsImages.EditById(id);
            }

            ViewBag.listTrips = new SelectList(_ClsTrips.GetAllTrips(), "TripId", "TripName");
            return View(img);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Save(ImageModel image, List<IFormFile> Files)
        {
            // لو TripId مش متحدد، ارجع على الفورم
            if (image.TripId == 0)
            {
                ViewBag.listTrips = new SelectList(_ClsTrips.GetAllTrips(), "TripId", "TripName");
                ModelState.AddModelError("TripId", "Please select a Trip");
                return View("Edit", image);
            }

            // رفع صورة جديدة لو موجودة
            if (Files != null && Files.Count > 0)
            {
                var uploadedImageName = await Helper.UploadImage(Files, "Trip");
                if (!string.IsNullOrEmpty(uploadedImageName))
                {
                    image.ImageName = uploadedImageName;
                }
            }

            // استدعاء الـ BL لحفظ البيانات (Insert أو Update)
            await _ClsImages.Save(image, Files);

            return RedirectToAction("List");
        }

        public ActionResult Delete(int? id)
        {
            if (id != null)
            {
                _ClsImages.DeleteById(id);
            }
            return RedirectToAction("List");
        }
    }
}
