using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Infrastructure.Services
{

    public sealed class FileStorageService(IWebHostEnvironment env, IConfiguration configuration) : IFileStorageService
    {
        private readonly string _root = Path.GetFullPath(configuration["FileStorage:RootPath"] ?? env.ContentRootPath);

        public async Task<string> SaveAsync(string folder, string fileName, Stream content, CancellationToken cancellationToken = default)
        {
            var directory = Path.Combine(_root, folder);
            Directory.CreateDirectory(directory);

            var fullPath = Path.Combine(directory, fileName);

            await using var target = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write);
            await content.CopyToAsync(target, cancellationToken);

            return $"~/{folder}/{fileName}";
        }

        public void Delete(string storedPath)
        {
            var relative = storedPath.TrimStart('~', '/', '\\');
            var fullPath = Path.GetFullPath(Path.Combine(_root, relative));

            // Never delete outside the storage root.
            if (fullPath.StartsWith(_root, StringComparison.OrdinalIgnoreCase) && File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public Stream? OpenRead(string storedPath)
        {
            var fullPath = ResolveSafe(storedPath);

            return fullPath is not null && File.Exists(fullPath)
                ? new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096,
                    FileOptions.Asynchronous | FileOptions.SequentialScan)
                : null;
        }

        // Never resolve outside the storage root.
        private string? ResolveSafe(string storedPath)
        {
            var relative = storedPath.TrimStart('~', '/', '\\');
            var fullPath = Path.GetFullPath(Path.Combine(_root, relative));

            return fullPath.StartsWith(_root, StringComparison.OrdinalIgnoreCase) ? fullPath : null;
        }
    }
}
