using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Interfaces.Services
{
    public interface IFileStorageService
    {
        // Saves the stream and returns the stored path, e.g. "~/SOW_PDF/abc.pdf".
        Task<string> SaveAsync(string folder, string fileName, Stream content, CancellationToken cancellationToken = default);
        void Delete(string storedPath);

        Stream? OpenRead(string storedPath);
    }
}
