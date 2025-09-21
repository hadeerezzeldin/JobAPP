using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace JopApp.Domain.Interfaces
{
    public interface IFileSystem
    {
        Task<String> SaveFilesAsync(IFormFile file, string FolderName = "uploads", CancellationToken cancellationToken = default);
        Task DeleteFilsAsync(string? relatibvePath);

    }
}
