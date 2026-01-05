namespace TripBookingSystem;

public interface ICategory
{
    public List<CategoryModel> GetAllCategories();
    public CategoryModel EditById(int?id);
    public bool Save(CategoryModel category);
    public bool DeleteById(int? id);
}
