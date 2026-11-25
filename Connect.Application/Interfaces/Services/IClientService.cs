using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using static Connect.Application.Common.Models.PdfFilesAttribute;

namespace Connect.Application.Interfaces.Services
{
    public interface IClientService
    {
        Task<ServiceResultInfo<ClientSaveResponseDto>> UpsertAsync(ClientDemographicsRequestDto request, int userID,
            CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientDemographicsResponseDto>> GetByIdAsync(int clientId,
            CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientDeleteResponseDto>> ClientDeleteAsync(int clientId, int userId, string userName,
           CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientContactSaveResponseDto>> ClientContactUpsertAsync(ClientContactRequestDto request, int ActorUserId, string ActorUsername
, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientContactResponseDto>> GetClientContactByIdAsync(int ccid,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ClientContactResponseDto>>> GetClientContactByClientIdAsync(int clientId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientContactDeleteResponseDto>> ClientContactDeleteAsync(int ccid, int clientId, int userId, string userName,
            CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientProcessSaveResponseDto>> ClientCompiledUpsertAsync(ClientProcessRequestDto request, int userID,
    CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientProcessResponseDto>> GetClientCompiledByIdAsync(int compiledId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ClientProcessResponseDto>>> GetClientCompiledByClientIdAsync(int clientId, bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientProcessDeleteResponseDto>> ClientCompiledDeleteAsync(int compiledId, int clientId, int userId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientSubProcessSaveResponseDto>> ClientCompiledSubProcessUpsertAsync(ClientSubProcessRequestDto request, int ActorUserId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientSubProcessResponseDto>> GetClientCompiledSubProcessByIdAsync(int compiledId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ClientSubProcessResponseDto>>> GetClientCompiledSubProcessByClientIdAsync(int clientId, int? parentId = null, bool includeInactive = false, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientActivitySaveResponseDto>> ClientActivityUpsertAsync(ClientActivityRequestDto request, int UserId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientActivityResponseDto>> GetClientActivityByIdAsync(int aid,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ClientActivityResponseDto>>> GetClientActivityByClientIdAsync(int clientId, int? processId = null, int? subProcessId = null, bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientActivityDeleteResponseDto>> ClientActivityDeleteAsync(int aid, int clientId, int userId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientSowSaveResponseDto>> ClientSowUpsertAsync(ClientSowRequestDto request, IReadOnlyList<ClientFileDto> files, int SowID, int userID, string Username, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientSowResponseDto>> GetClientSowByIdAsync(int sowId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ClientSowResponseDto>>> GetClientSowByClientIdAsync(int clientId, int? processId = null, bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientSowDeleteResponseDto>> ClientSowDeleteAsync(int sowId, int clientId, int userId, string userName,
            CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<ClientFileStreamDto>> GetClientSowFileAsync(int sowId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientFileStreamDto>> GetClientMsaFileAsync(int msaId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientFileStreamDto>> GetClientOtherDocFileAsync(int odsId, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientMsaSaveResponseDto>> ClientMsaUpsertAsync(ClientMsaRequestDto request,
    IReadOnlyList<ClientFileDto> files, int msaId, int userId, string userName, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientMsaResponseDto>> GetClientMsaByIdAsync(int msaId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ClientMsaResponseDto>>> GetClientMsaByClientIdAsync(int clientId, bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientMsaDeleteResponseDto>> ClientMsaDeleteAsync(int msaId, int clientId, int userId, string userName,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientOtherDocSaveResponseDto>> ClientOtherDocUpsertAsync(ClientOtherDocRequestDto request,
    IReadOnlyList<ClientFileDto> files, int odsId, int userId, string userName, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientOtherDocResponseDto>> GetClientOtherDocByIdAsync(int odsId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ClientOtherDocResponseDto>>> GetClientOtherDocByClientIdAsync(int clientId, bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientOtherDocDeleteResponseDto>> ClientOtherDocDeleteAsync(int odsId, int clientId, int userId, string userName,
            CancellationToken cancellationToken = default);
        Task<ServiceResultInfo<PagedResponseDto<ClientDemographicsResponseDto>>> GetGridAsync(int page, int pageSize, string? search, string? sortBy, string? sortDirection, CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientSopSaveResponseDto>> ClientSopUpsertAsync(
    ClientSopRequestDto request,
    IReadOnlyList<ClientFileDto> files,
    int sopId,
    int userId,
    string userName,
    CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientSopResponseDto>> GetClientSopByIdAsync(
            int sopId,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<List<ClientSopResponseDto>>> GetClientSopByClientIdAsync(
            int clientId,
            bool includeInactive = false,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientSopDeleteResponseDto>> ClientSopDeleteAsync(
            int sopId,
            int clientId,
            int userId,
            string userName,
            CancellationToken cancellationToken = default);

        Task<ServiceResultInfo<ClientFileStreamDto>> GetClientSopFileAsync(
    int sopId,
    CancellationToken cancellationToken = default);
    }
}
