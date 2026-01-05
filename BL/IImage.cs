namespace TripBookingSystem;

public interface IImage
{
    public List<ImageModel> GetAllImages();
    public ImageModel EditById(int? id);
    public Task<bool> Save(ImageModel image, List<IFormFile> Files);
    public bool DeleteById(int? id);
}
