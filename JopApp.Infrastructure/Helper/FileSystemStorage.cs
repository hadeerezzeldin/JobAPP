using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JopApp.Domain.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
namespace JopApp.Infrastructure.Helper
{
    public class FileSystemStorage : IFileSystem
    {
        private readonly IWebHostEnvironment web;
        private readonly string[] allowedExt  = new string[] { ".jpg", ".jpeg", ".png" };
        private const long maxFileSize = 5 * 1024 * 1024; 

        public FileSystemStorage(IWebHostEnvironment web )
        {
            this.web = web;
        }
        public async Task<string> SaveFilesAsync(IFormFile file, string FolderName = "uploads", CancellationToken cancellationToken = default)
        {
           if(file ==null || file.Length ==0) throw new ArgumentException("File is empty");
            if (file.Length > maxFileSize) throw new ArgumentException("File size exceeds the maximum limit of 5MB");
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();  
            if(!String.IsNullOrEmpty(ext) || !allowedExt.Contains(ext))
                throw new InvalidOperationException("Invalid file type. Only .jpg, .jpeg, .png files are allowed.");
            if(!string.IsNullOrEmpty(file.ContentType)&&!file.ContentType.StartsWith("image/"))
                throw new InvalidOperationException("Invalid file type. Only image files are allowed.");

            var webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadsFolder = Path.Combine(webRoot, FolderName);
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);
            var fileName = $"Guid.NewGuid(){ext}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream (filePath, FileMode.Create);
            await file.CopyToAsync(stream, cancellationToken);
            return Path.Combine(FolderName, fileName).Replace("\\", "/");


        }

        public Task DeleteFilsAsync(string? relatibvePath)
        {
            if(string.IsNullOrEmpty(relatibvePath))
                return Task.CompletedTask;
            var webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var fullPath = Path.Combine(webRoot, relatibvePath);
            if(File.Exists(fullPath))
                File.Delete(fullPath);
            return Task.CompletedTask;
        }
    }
}
