

namespace TripBookingSystem;

public class ClsCategory : ICategory
{
    private readonly TripBookingDBContext _Context;
    public ClsCategory(TripBookingDBContext context)
    {
        _Context = context;
    }
    public bool DeleteById(int? id)
    {
        try
        {
            var deleteCategory = _Context.TbCategories.FirstOrDefault(a => a.CategoryId == id);
            if (deleteCategory == null)
            {
                return false;
            }
            _Context.TbCategories.Remove(deleteCategory);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }

    }

    public CategoryModel EditById(int? id)
    {
        try
        {
            var editCategory = _Context.TbCategories.FirstOrDefault(a => a.CategoryId == id);
            return editCategory;
        }
        catch
        {
            return new CategoryModel();
        }
    }

    public List<CategoryModel> GetAllCategories()
    {
        try
        {
            var Category = _Context.TbCategories.ToList();
            return Category;
        }
        catch
        {
            return new List<CategoryModel>();
        }
    }

    public bool Save(CategoryModel category)
    {
        try
        {
            if (category.CategoryId == 0)
            {
                _Context.TbCategories.Add(category);
            }
            else
            {
                var saveEditCategory = _Context.TbCategories.FirstOrDefault(a => a.CategoryId == category.CategoryId);
                if (saveEditCategory == null)
                {
                    return false;
                }
                saveEditCategory.CategoryName = category.CategoryName;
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
