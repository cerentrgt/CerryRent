using Microsoft.AspNetCore.Http;

namespace Core.Utilities.FileOperations
{
    public interface IImageStorage
    {
        string Save(IFormFile imageFile);
        void Delete(string fileName);
    }
}
