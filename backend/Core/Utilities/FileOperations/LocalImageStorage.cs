using System;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Core.Utilities.FileOperations
{
    public class LocalImageStorage : IImageStorage
    {
        private readonly string _uploadPath;

        public LocalImageStorage(IWebHostEnvironment environment)
        {
            _uploadPath = Path.Combine(environment.WebRootPath, "uploads");
        }

        public string Save(IFormFile imageFile)
        {
            var extension = ImageFormat.DetectExtension(imageFile)
                ?? throw new InvalidOperationException("Desteklenmeyen resim türü.");

            Directory.CreateDirectory(_uploadPath);
            var fileName = Guid.NewGuid() + extension;
            using var stream = new FileStream(Path.Combine(_uploadPath, fileName), FileMode.CreateNew);
            imageFile.CopyTo(stream);
            return fileName;
        }

        public void Delete(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;
            File.Delete(Path.Combine(_uploadPath, Path.GetFileName(fileName)));
        }
    }
}
