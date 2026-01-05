using Microsoft.AspNetCore.Mvc;
using TripBookingSystem;

namespace TripBookingSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategory _ClsCategories;
        public CategoryController(TripBookingDBContext context, ICategory category)
        {

            _ClsCategories = category;
        }
        // GET: CategoryController
        public ActionResult List()
        {
            return View(_ClsCategories.GetAllCategories());
        }

        public ActionResult Edit(int? id)
        {
            var Category = new CategoryModel();
            if (id != null)
            {
                Category = _ClsCategories.EditById(id);
            }
            return View(Category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(CategoryModel category)
        {
            if (!ModelState.IsValid)
            {
                return View("Edit", category);
            }
            _ClsCategories.Save(category);
            return RedirectToAction("List");
        }

         public ActionResult Delete(int? id)
         {
            if(id != null)
            {
             _ClsCategories.DeleteById(id);
            }
            return RedirectToAction("List");
         }
    }
}

