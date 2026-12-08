using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Services
{
    public interface IImageManagementService
    {
        Task<List<string>> UploadImageAsync(IEnumerable<IFormFile> files, string folder);
        bool DeleteImage(string path);
    }
}
