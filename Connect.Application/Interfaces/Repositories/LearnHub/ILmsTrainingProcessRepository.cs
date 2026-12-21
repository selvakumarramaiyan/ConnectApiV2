using Connect.Application.DTOs.Responses.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ILmsTrainingProcessRepository
    {
        Task<List<LmsTrainingProcessResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<LmsTrainingProcessResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default);
        Task<LmsTrainingProcessResponseDto> AddAsync(string training, CancellationToken cancellationToken = default);
        Task<LmsTrainingProcessResponseDto?> UpdateAsync(int vId, string training, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(int vId, CancellationToken cancellationToken = default);
    }
}
