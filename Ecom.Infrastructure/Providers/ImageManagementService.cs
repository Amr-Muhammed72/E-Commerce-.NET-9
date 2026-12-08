using Ecom.Core.Interfaces.Providers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;

namespace Ecom.Infrastructure.Providers
{
    public class ImageManagementService : IImageManagementService
    {
        private readonly string _rootPath;

        public ImageManagementService(IFileProvider fileProvider)
        {
            _rootPath = fileProvider.GetFileInfo("").PhysicalPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        }

        public async Task<List<string>> UploadImageAsync(IEnumerable<IFormFile> files, string folder)
        {
            folder = string.Concat(folder.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'));
            if (string.IsNullOrEmpty(folder))
                folder = "misc";

            var directory = Path.Combine(_rootPath, "Images", folder);
            Directory.CreateDirectory(directory);

            var paths = new List<string>();
            foreach (var file in files.Where(f => f.Length > 0))
            {
                var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(file.FileName).ToLowerInvariant()}";

                await using (var stream = new FileStream(Path.Combine(directory, fileName), FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                paths.Add($"Images/{folder}/{fileName}");
            }

            return paths;
        }

        public bool DeleteImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, path));
            if (!fullPath.StartsWith(Path.GetFullPath(_rootPath)) || !File.Exists(fullPath))
                return false;

            File.Delete(fullPath);
            return true;
        }
    }
}
