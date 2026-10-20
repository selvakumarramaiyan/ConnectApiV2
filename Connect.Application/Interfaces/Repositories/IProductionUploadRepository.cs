using Connect.Application.DTOs.Requests;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IProductionUploadRepository
    {
        Task<int> BulkInsertAsync(List<ProductionUploadRowDto> rows, int clientId,
            string createdBy, CancellationToken cancellationToken = default);
    }
}
