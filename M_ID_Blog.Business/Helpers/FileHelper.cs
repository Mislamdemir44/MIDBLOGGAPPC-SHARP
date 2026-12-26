using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace M_ID_Blog.Business.Helpers
{
    public enum UploadKind
    {
        Image,
        Video
    }

    public static class FileHelper
    {
        public const long MaxImageBytes = 5 * 1024 * 1024;
        public const long MaxVideoBytes = 25 * 1024 * 1024;

        private static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private static readonly string[] VideoExtensions = { ".mp4", ".webm" };

        /// <summary>Returns an error message, or null when the file may be stored.</summary>
        public static string? Validate(IFormFile? file, UploadKind kind)
        {
            if (file == null || file.Length == 0)
                return null;

            // The files are served from this site, so only known media types are accepted.
            var allowed = kind == UploadKind.Image ? ImageExtensions : VideoExtensions;
            var limit = kind == UploadKind.Image ? MaxImageBytes : MaxVideoBytes;

            if (!allowed.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
                return $"Yalnızca şu dosya türleri yüklenebilir: {string.Join(", ", allowed)}";

            return file.Length > limit ? $"Dosya en fazla {limit / 1024 / 1024} MB olabilir." : null;
        }

        public static async Task<string?> SaveFileAsync(IFormFile file, string folderName, UploadKind kind, IWebHostEnvironment env)
        {
            if (file.Length == 0)
                return null;

            var error = Validate(file, kind);
            if (error != null)
                throw new InvalidOperationException(error);

            var uploadsFolderPath = Path.Combine(env.WebRootPath, "uploads", folderName);
            Directory.CreateDirectory(uploadsFolderPath);

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();
            await using var fileStream = new FileStream(Path.Combine(uploadsFolderPath, fileName), FileMode.Create);
            await file.CopyToAsync(fileStream);

            return $"/uploads/{folderName}/{fileName}";
        }

        public static void DeleteFile(string? filePath, IWebHostEnvironment env)
        {
            if (string.IsNullOrEmpty(filePath))
                return;

            var fullPath = Path.Combine(env.WebRootPath, filePath.TrimStart('/'));
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
