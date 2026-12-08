using Ecom.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Services
{
    public class ImageManagementService : IImageManagementService
    {
        private readonly IFileProvider _fileProvider;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long _maxFileSize = 5 * 1024 * 1024; // 5MB
        
        public ImageManagementService(IFileProvider fileProvider)
        {
            _fileProvider = fileProvider;
        }
        
        public async Task<List<string>> UploadImageAsync(IFormFileCollection files, string src)
        {
            List<string> uploadedFilePaths = new List<string>();
            
            // Validate and sanitize the src parameter
            if (string.IsNullOrWhiteSpace(src))
            {
                throw new ArgumentException("Source parameter cannot be null or empty.", nameof(src));
            }
            
            // Remove any potential path traversal characters
            src = src.Replace("..", "").Replace("/", "").Replace("\\", "");
            
            try
            {
                // Get the physical root path from the file provider
                var rootInfo = _fileProvider.GetFileInfo("");
                var wwwrootPath = rootInfo.PhysicalPath ?? Directory.GetCurrentDirectory();
                
                var imageDirectory = Path.Combine(wwwrootPath, "Images", src);
                
                if (!Directory.Exists(imageDirectory))
                {
                    Directory.CreateDirectory(imageDirectory);
                }
                
                foreach (var file in files)
                {
                    if (file.Length > 0)
                    {
                        // Validate file size
                        if (file.Length > _maxFileSize)
                        {
                            throw new InvalidOperationException($"File {file.FileName} exceeds maximum size of 5MB.");
                        }
                        
                        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                        
                        // Validate file extension
                        if (!_allowedExtensions.Contains(fileExtension))
                        {
                            throw new InvalidOperationException($"File type {fileExtension} is not allowed. Only image files are permitted.");
                        }
                        
                        var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
                        var filePath = Path.Combine(imageDirectory, uniqueFileName);
                        
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        
                        var relativePath = Path.Combine("Images", src, uniqueFileName).Replace("\\", "/");
                        uploadedFilePaths.Add(relativePath);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to upload images: {ex.Message}", ex);
            }
            
            return uploadedFilePaths;
        }
        
        public Task<bool> DeleteImageAsync(string src)
        {
            if (string.IsNullOrWhiteSpace(src))
            {
                return Task.FromResult(false);
            }
            
            try
            {
                var info = _fileProvider.GetFileInfo(src);
                
                if (info.Exists && !string.IsNullOrEmpty(info.PhysicalPath))
                {
                    File.Delete(info.PhysicalPath);
                    return Task.FromResult(true);
                }
            }
            catch (Exception)
            {
                // Log the exception if you have a logging mechanism
                return Task.FromResult(false);
            }
            
            return Task.FromResult(false);
        }
    }
}
