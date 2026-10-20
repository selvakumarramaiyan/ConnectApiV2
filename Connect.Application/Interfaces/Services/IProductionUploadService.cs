using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses;

namespace Connect.Application.Interfaces.Services
{
    public interface IProductionUploadService
    {
        Task<ServiceResultInfo<ProductionUploadResponseDto>> UploadAsync(Stream stream,
            string fileName, long fileLength, int clientId,
            string createdBy, CancellationToken cancellationToken = default);
    }
}
