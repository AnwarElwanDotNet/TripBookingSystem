using LapShop;
using Microsoft.EntityFrameworkCore;

namespace TripBookingSystem;

public class ClsImage : IImage
{
    private readonly TripBookingDBContext _Context;
    public ClsImage(TripBookingDBContext context)
    {
        _Context = context;
    }

    public bool DeleteById(int? id)
    {
        try
        {
            var deleteImage = _Context.TbImages.FirstOrDefault(a => a.ImageId == id);
            if (deleteImage == null) return false;

        
            DeleteImageFile(deleteImage.ImageName);

            _Context.TbImages.Remove(deleteImage);
            _Context.SaveChanges();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public ImageModel EditById(int? id)
    {
        try
        {
            var editImage = _Context.TbImages.FirstOrDefault(a => a.ImageId == id);
            if (editImage == null) return new ImageModel();
            return editImage;
        }
        catch
        {
            return new ImageModel();
        }
    }

    public List<ImageModel> GetAllImages()
    {
        try
        {
            var images = _Context.TbImages.Include(t => t.TbTrip).ToList();
            return images;
        }
        catch
        {
            return new List<ImageModel>();
        }
    }

    public async Task<bool> Save(ImageModel image, List<IFormFile> Files)
    {
        try
        {
            if (image.ImageId == 0) 
            {
                if (Files != null && Files.Count > 0)
                {
                    image.ImageName = await Helper.UploadImage(Files, "Trip");
                }
                _Context.TbImages.Add(image);
            }
            else 
            {
                var editImage = await _Context.TbImages.FindAsync(image.ImageId);
                if (editImage == null) return false;

                editImage.TripId = image.TripId;

                if (Files != null && Files.Count > 0)
                {
          
                    DeleteImageFile(editImage.ImageName);

              
                    editImage.ImageName = await Helper.UploadImage(Files, "Trip");
                }
            }

            await _Context.SaveChangesAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }


    private void DeleteImageFile(string imageName)
    {
        if (string.IsNullOrEmpty(imageName)) return;

        string filePath = Path.Combine(Directory.GetCurrentDirectory(),
            @"wwwroot\Admin\assets\images\Trip", imageName);

        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
    }
}
