namespace Foundly_V._01.Services
{
    // Saves item photos to wwwroot/uploads and deletes them again.
    // Used by AdminController for Create, Edit and Delete.
    public class ImageStorage
    {
        public const long MaxBytes = 5 * 1024 * 1024; // 5 MB, as in the design
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private const string UploadFolder = "uploads";

        private readonly IWebHostEnvironment _env;

        public ImageStorage(IWebHostEnvironment env)
        {
            _env = env;
        }

        // Returns an error message, or null when the file is OK.
        public string? Validate(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension) || !file.ContentType.StartsWith("image/"))
                return "Upload a JPG, PNG or WebP image.";
            if (file.Length == 0)
                return "The photo is empty. Choose another file.";
            if (file.Length > MaxBytes)
                return "The photo is larger than 5 MB.";
            return null;
        }

        // Saves the file under a random name and returns its URL, e.g. "/uploads/3f2a….jpg".
        public async Task<string> SaveAsync(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, UploadFolder);
            Directory.CreateDirectory(folder);

            // A random name: never trust the uploaded file name
            var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";
            await using var stream = File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);

            return $"/{UploadFolder}/{fileName}";
        }

        // Deletes a photo that was uploaded through this class.
        // Other images (the seeded sample photos in /img) are left alone.
        public void Delete(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath) || !imagePath.StartsWith($"/{UploadFolder}/"))
                return;

            var fullPath = Path.Combine(_env.WebRootPath, UploadFolder, Path.GetFileName(imagePath));
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
