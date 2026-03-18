namespace Hotelmanagement.Extensions
{
    public static class FileUtility
    {
        private static string? _webRootPath;

        /// <summary>
        /// Initialize utility with IWebHostEnvironment. Call once in Program.cs.
        /// </summary>
        public static void Configure(IWebHostEnvironment env)
        {
            _webRootPath = env.WebRootPath;
        }

        /// <summary>
        /// Saves a file into /images/{folderName}/ folder.
        /// </summary>
        public static Task<(bool success, string? filePath, string? errorMessage)> SaveFileAsync(IFormFile file, string folderName)
        {
            return SaveInternalAsync(file, folderName);
            //return SaveInternalAsync(file, Path.Combine("images", folderName));
        }

        /// <summary>
        /// Saves a file into /profiles/ folder.
        /// </summary>
        public static Task<(bool success, string? filePath, string? errorMessage)> SaveProfileImageAsync(IFormFile file)
        {
            return SaveInternalAsync(file, "profiles");
        }

        /// <summary>
        /// Internal reusable method – all saving logic in one place.
        /// </summary>
        private static async Task<(bool success, string? filePath, string? errorMessage)> SaveInternalAsync(IFormFile file, string relativeFolder)
        {
            if (_webRootPath == null)
                throw new InvalidOperationException("FileUtility is not configured. Call Configure() in Program.cs.");

            if (file == null || file.Length == 0)
                return (false, null, "File is empty or null.");

            if (file.Length > 5 * 1024 * 1024)
                return (false, null, "File size exceeds 5MB limit.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();

            if (string.IsNullOrEmpty(ext) || !allowedExtensions.Contains(ext))
                return (false, null, "Only JPG, JPEG, and PNG files are allowed.");           

            var uniqueName = $"{Guid.NewGuid()}{ext}";

            // Sanitize the relative folder (Remove leading slashes)
            var cleanFolder = relativeFolder.TrimStart('\\', '/');

            // Use .TrimStart('\\', '/') to ensure it's treated as a relative path
            var saveFolder = Path.Combine(_webRootPath, cleanFolder);
            // Check if the directory does not exist, then create it
            if (!Directory.Exists(saveFolder))
            {
                Directory.CreateDirectory(saveFolder);
            }

            var filePath = Path.Combine(saveFolder, uniqueName);
            try
            {
                //using var stream = new FileStream(filePath, FileMode.Create);
                //await file.CopyToAsync(stream);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return web-friendly path: /profiles/name.png OR /images/folder/name.png
                var finalPath = Path.Combine("/", cleanFolder, uniqueName).Replace("\\", "/");

                return (true, finalPath, null);
            }
            catch (Exception ex)
            {
                return (false, null, $"Error saving file: {ex.Message}");
            }
        }

    }
}
