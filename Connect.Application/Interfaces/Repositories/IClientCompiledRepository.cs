using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Responses;
using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientCompiledRepository
    {
        Task AddClientCompiledAsync(ClientCompiled compiled, CancellationToken cancellationToken = default);
        Task<int> GetNextClientCompiledPsidAsync(CancellationToken cancellationToken = default);
        Task<ClientCompiled?> GetTrackedClientCompiledByIdAsync(int compiledId, int clientId, bool activeOnly, CancellationToken cancellationToken = default);
        Task<ClientProcessResponseDto?> GetClientCompiledByIdAsync(int compiledId, CancellationToken cancellationToken = default);
        Task<List<ClientProcessResponseDto>> GetClientCompiledByClientIdAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default);
        Task<ClientSubProcessResponseDto?> GetClientCompiledSubProcessByIdAsync(int compiledId, CancellationToken cancellationToken = default);
        Task<List<ClientSubProcessResponseDto>> GetClientCompiledSubProcessesAsync(int clientId, int? parentId, bool includeInactive, CancellationToken cancellationToken = default);
        Task<string?> GetClientCompiledProcessNameAsync(int compiledId, int clientId, CancellationToken cancellationToken = default);
        Task<List<DropdownItemDto>> GetUserAssignedProcessesAsync(int clientId, int actorUserId, CancellationToken cancellationToken = default);
        Task<bool> ProcessExistsAsync(int clientId, string processName, int? excludeCompiledId, CancellationToken ct);
        Task<bool> SubProcessExistsAsync(int clientId,int parentId,string subProcessName,int? excludeCompiledId,CancellationToken ct);
        //Task<ClientHierarchyDeleteResponseDto?> DeleteProcessAsync(int compiledId,int clientId,int userId,DateTime? termDate,CancellationToken cancellationToken = default);
        //Task<ClientHierarchyDeleteResponseDto?> DeleteSubProcessAsync(int compiledId,int clientId,int userId,DateTime? termDate,CancellationToken cancellationToken = default);

    }
}
