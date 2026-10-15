using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;

namespace Connect.Application.Interfaces.Services
{
    public interface IActivityService
    {
        Task<ServiceResultInfo<int>> SaveAsync(ActivitySaveRequestDto request, CancellationToken cancellationToken = default);
    }
}
