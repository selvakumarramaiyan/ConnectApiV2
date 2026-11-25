using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface IPhotoStorage
    {
        Task<(string? Path, string? Error)> SaveAsync(IFormFile file, CancellationToken ct);
        void Delete(string path);
        Task<(byte[]? Content, string ContentType)> GetAsync( string path, CancellationToken ct);
    }
}
