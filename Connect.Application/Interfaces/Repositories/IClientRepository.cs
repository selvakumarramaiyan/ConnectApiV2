using Connect.Application.DTOs.Responses;
using Connect.Application.Mappings;
using Connect.Domain.Entities;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IClientRepository
    {
        Task AddAsync(Client client, CancellationToken cancellationToken = default);
        Task<Client?> GetTrackedByIdAsync(int clientId, CancellationToken cancellationToken = default);
        Task<ClientDemographicsResponseDto?> GetByIdAsync(int clientId, CancellationToken cancellationToken = default);
        Task ClientContactAddAsync(ClientContact contact, CancellationToken cancellationToken = default);

        // Tracked + Active = 1 (same filter as SP_Update_Client_Contact). Used by update and delete.
        Task<ClientContact?> GetTrackedClientContactActiveAsync(int ccid, int clientId, CancellationToken cancellationToken = default);

        Task<ClientContactResponseDto?> GetClientContactByIdAsync(int ccid, CancellationToken cancellationToken = default);

        Task<List<ClientContactResponseDto>> GetClientContactByClientIdAsync(int clientId, CancellationToken cancellationToken = default);

        Task AddClientCompiledAsync(ClientCompiled compiled, CancellationToken cancellationToken = default);

        Task<int> GetNextClientCompiledPsidAsync(CancellationToken cancellationToken = default);

        Task<ClientCompiled?> GetTrackedClientCompiledByIdAsync(int compiledId, int clientId, bool activeOnly, CancellationToken cancellationToken = default);

        Task<ClientProcessResponseDto?> GetClientCompiledByIdAsync(int compiledId, CancellationToken cancellationToken = default);

        Task<List<ClientProcessResponseDto>> GetClientCompiledByClientIdAsync(int clientId, bool includeInactive, CancellationToken cancellationToken = default);


        Task<ClientSubProcessResponseDto?> GetClientCompiledSubProcessByIdAsync(int compiledId, CancellationToken cancellationToken = default);

        Task<List<ClientSubProcessResponseDto>> GetClientCompiledSubProcessesAsync(int clientId, int? parentId, bool includeInactive, CancellationToken cancellationToken = default);

        Task AddClientActivityAsync(ActivityMaster activity, CancellationToken cancellationToken = default);

        Task<ActivityMaster?> GetTrackedClientActivityByIdAsync(int aid, int clientId, bool activeOnly,
            CancellationToken cancellationToken = default);

        Task<ClientActivityResponseDto?> GetClientActivityByIdAsync(int aid,
            CancellationToken cancellationToken = default);

        Task<List<ClientActivityResponseDto>> GetClientActivitiesAsync(int clientId, int? processId, int? subProcessId, bool includeInactive,
            CancellationToken cancellationToken = default);

        Task AddClientSowAsync(ClientSow sow, CancellationToken cancellationToken = default);

        Task<ClientSow?> GetTrackedClientSowByIdAsync(int sowId, int clientId, bool activeOnly,
            CancellationToken cancellationToken = default);

        Task<ClientSowResponseDto?> GetClientSowByIdAsync(int sowId,
            CancellationToken cancellationToken = default);

        Task<List<ClientSowResponseDto>> GetClientSowsAsync(int clientId, int? processId, bool includeInactive,
            CancellationToken cancellationToken = default);

        Task<string?> GetClientNameAsync(int clientId, CancellationToken cancellationToken = default);

        Task<string?> GetClientCompiledProcessNameAsync(int compiledId, int clientId,
            CancellationToken cancellationToken = default);


        Task AddClientMsaAsync(ClientMsa msa, CancellationToken cancellationToken = default);

        Task<ClientMsa?> GetTrackedClientMsaByIdAsync(int msaId, int clientId, bool activeOnly,
            CancellationToken cancellationToken = default);

        Task<ClientMsaResponseDto?> GetClientMsaByIdAsync(int msaId,
            CancellationToken cancellationToken = default);

        Task<List<ClientMsaResponseDto>> GetClientMsasAsync(int clientId, bool includeInactive,
            CancellationToken cancellationToken = default);

        Task AddClientOtherDocAsync(ClientOtherDoc doc, CancellationToken cancellationToken = default);

        Task<ClientOtherDoc?> GetTrackedClientOtherDocByIdAsync(int odsId, int clientId, bool activeOnly,
            CancellationToken cancellationToken = default);

        Task<ClientOtherDocResponseDto?> GetClientOtherDocByIdAsync(int odsId,
            CancellationToken cancellationToken = default);

        Task<List<ClientOtherDocResponseDto>> GetClientOtherDocsAsync(int clientId, bool includeInactive,
            CancellationToken cancellationToken = default);
        Task<PagedResponseDto<ClientDemographicsResponseDto>> GetGridAsync(int page, int pageSize, string? search, string? sortBy, string? sortDirection, CancellationToken cancellationToken = default);

        Task AddClientSopAsync(
    ClientSop sop,
    CancellationToken cancellationToken = default);

        Task<ClientSop?> GetTrackedClientSopByIdAsync(
            int sopId,
            int clientId,
            int? activityId,
            bool activeOnly,
            CancellationToken cancellationToken = default);

        Task<ClientSopResponseDto?> GetClientSopByIdAsync(
            int sopId,
            CancellationToken cancellationToken = default);

        Task<List<ClientSopResponseDto>> GetClientSopsAsync(
            int clientId,
            bool includeInactive,
            CancellationToken cancellationToken = default);

    }
}
