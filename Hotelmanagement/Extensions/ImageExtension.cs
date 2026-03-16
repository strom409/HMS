using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;

namespace Hotelmanagement.Extensions
{
    public static class ImageExtension
    {
        /// <summary>
        /// Resizes and compresses an image while maintaining quality.
        /// </summary>
        /// <param name="file">Uploaded image file</param>
        /// <param name="uploadsFolder">Target folder to save the processed image</param>
        /// <param name="maxWidth">Maximum width of the resized image</param>
        /// <param name="maxHeight">Maximum height of the resized image</param>
        /// <param name="quality">Compression quality (JPG only, 1-100)</param>
        /// <returns>Returns the saved file path (relative)</returns>
        public static async Task<string> SaveResizedImageAsync(this IFormFile file, string uploadsFolder, 
            int maxWidth = 600, int maxHeight = 600, int quality = 80)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException("Invalid file type. Allowed: .jpg, .jpeg, .png, .gif");

            if (file.Length > 5 * 1024 * 1024) // 5MB max (before processing)
                throw new InvalidOperationException("File size exceeds the maximum allowed limit of 5MB.");

            // Ensure upload directory exists
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Generate a unique filename with the original extension
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var image = Image.Load(file.OpenReadStream()))
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(maxWidth, maxHeight),
                    Mode = ResizeMode.Max // Maintain aspect ratio
                }));
                // Set encoder based on original format
                IImageEncoder encoder = extension switch
                {
                    ".png" => new PngEncoder { CompressionLevel = PngCompressionLevel.BestCompression },
                    _ => new JpegEncoder { Quality = quality } // Default to JPG for better compression
                };

                // Save the image
                await image.SaveAsync(filePath, encoder);  // Save with quality options
            }
            return $"/ProfileImage/{uniqueFileName}"; // Return relative path
        }
    }

}
