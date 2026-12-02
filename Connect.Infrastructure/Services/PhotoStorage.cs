using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Infrastructure.Services
{
    public sealed class PhotoStorage(IConfiguration configuration) : IPhotoStorage
    {
        private const long MaxBytes = 2 * 1024 * 1024;
        private static readonly Dictionary<string, byte[]> Signatures = new()
        {
            [".jpg"] = [0xFF, 0xD8, 0xFF],
            [".jpeg"] = [0xFF, 0xD8, 0xFF],
            [".png"] = [0x89, 0x50, 0x4E, 0x47]
        };
        private string Folder => Path.Combine(configuration["FileStorage:RootPath"]!, configuration["FileStorage:EmployeeGalleryPath"]!.Replace("/", "\\"));
        public async Task<(string? Path, string? Error)> SaveAsync(IFormFile file, CancellationToken ct)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!Signatures.TryGetValue(ext, out var signature))
                return (null, "Photo must be a .jpg, .jpeg or .png file.");

            if (file.Length is 0 or > MaxBytes)
                return (null, "Photo must be between 1 byte and 2 MB.");

            await using var input = file.OpenReadStream();

            var header = new byte[signature.Length];
            var read = await input.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
            if (read < signature.Length || !header.AsSpan().SequenceEqual(signature))
                return (null, "Photo content does not match its file type.");

            input.Seek(0, SeekOrigin.Begin);

            Directory.CreateDirectory(Folder);
            var name = $"{Guid.NewGuid():N}{ext}";            // never use the client's file name
            await using (var fs = File.Create(Path.Combine(Folder, name)))
                await input.CopyToAsync(fs, ct);

            return ($"~/{configuration["FileStorage:EmployeeGalleryPath"]!}/{name}", null);    // same format the old app stored
        }

        public void Delete(string path)
        {
            var full = Path.Combine(Folder, Path.GetFileName(path));
            if (File.Exists(full)) File.Delete(full);
        }

        public async Task<(byte[]? Content, string ContentType)> GetAsync( string path, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(path))
                return (null, "application/octet-stream");

            var relativePath = path.Replace("~/Upload/Emp_Gallery/", "");
            var fullPath = Path.GetFullPath(Path.Combine(Folder, relativePath));

            // Prevent access outside the employee gallery folder.
            var folderPath = Path.GetFullPath(Folder)
                .TrimEnd(Path.DirectorySeparatorChar)
                + Path.DirectorySeparatorChar;

            if (!fullPath.StartsWith(folderPath, StringComparison.OrdinalIgnoreCase))
                return (null, "application/octet-stream");

            if (!File.Exists(fullPath))
                return (null, "application/octet-stream");

            var content = await File.ReadAllBytesAsync(fullPath, ct);

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".webp" => "image/webp",
                _ => "application/octet-stream"
            };

            return (content, contentType);
        }
    }
}
