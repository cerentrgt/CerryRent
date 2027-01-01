using System;
using Microsoft.AspNetCore.Http;

namespace Core.Utilities.FileOperations
{
    public static class ImageFormat
    {
        private static readonly byte[] Jpeg = { 0xFF, 0xD8, 0xFF };
        private static readonly byte[] Png = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

        // Dosya adı ve Content-Type istemciden gelir, değiştirilebilir. Bu yüzden içeriğin ilk baytlarına bakılır.
        // Desteklenmeyen türde null döner.
        public static string DetectExtension(IFormFile file)
        {
            Span<byte> header = stackalloc byte[8];
            using var stream = file.OpenReadStream();
            var read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
            header = header[..read];

            if (header.StartsWith(Jpeg)) return ".jpg";
            if (header.StartsWith(Png)) return ".png";
            return null;
        }
    }
}
