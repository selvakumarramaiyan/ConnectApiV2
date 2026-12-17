using AutoMapper;
using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Net;


namespace Connect.Application.Services
{
    public class ClientSowService(IClientSowRepository repository, IClientRepository clientRepository ,IClientCompiledRepository clientCompiledRepository, IFileStorageService fileStorage, IUnitOfWork unitOfWork, ILogger<ClientSowService> logger, IMapper mapper) : IClientSowService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<ClientSowResponseDto>>> GetGridAsync(
    int clientId,
    int page,
    int pageSize,
    string? search,
    string? sortBy,
    string? sortDirection,
    bool includeInactive,
    int? processId,
    CancellationToken cancellationToken = default)
        {
            const string operationName = "GetClientSowGridAsync";

            logger.LogInformation(
                "STEP:[1] | {Operation} | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
                operationName, clientId, page, pageSize);

            if (clientId <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientSowResponseDto>>
                    .ErrorResult(
                        "Invalid client ID.",
                        HttpStatusCode.BadRequest);
            }

            if (processId.HasValue && processId.Value <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientSowResponseDto>>
                    .ErrorResult(
                        "Invalid process ID.",
                        HttpStatusCode.BadRequest);
            }

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 1000);

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            if (search?.Length > 200)
            {
                return ServiceResultInfo<PagedResponseDto<ClientSowResponseDto>>
                    .ErrorResult(
                        "Search cannot exceed 200 characters.",
                        HttpStatusCode.BadRequest);
            }

            sortBy = string.IsNullOrWhiteSpace(sortBy)
                ? "CreatedDate"
                : sortBy.Trim();

            sortDirection = string.Equals(
                sortDirection,
                "ASC",
                StringComparison.OrdinalIgnoreCase)
                    ? "ASC"
                    : "DESC";

            logger.LogInformation(
                "STEP:[2] | {Operation} | Validation completed.",
                operationName);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetGridAsync(
                    clientId,
                    page,
                    pageSize,
                    search,
                    sortBy,
                    sortDirection,
                    includeInactive,
                    processId,
                    ct),

                resultHandler: data =>
                    ServiceResultInfo<PagedResponseDto<ClientSowResponseDto>>
                        .SuccessResult(
                            "SOW grid retrieved successfully.",
                            data),

                logger: logger,

                operationName: operationName,

                logContext: new
                {
                    ClientId = clientId,
                    Page = page,
                    PageSize = pageSize,
                    IncludeInactive = includeInactive,
                    ProcessId = processId
                },

                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSowSaveResponseDto>> ClientSowUpsertAsync(ClientSowRequestDto request, IReadOnlyList<ClientFileDto> files,int ClientId, int SowId, int UserID, string Username, CancellationToken cancellationToken = default)
        {
            string SowFolder = "SOW_PDF";

            const string operationName = nameof(ClientSowUpsertAsync);

            bool isCreated = SowId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. SowId: {SowId}, ClientId: {ClientId}, Files: {FileCount}, IsCreated: {IsCreated}",
                operationName, SowId, ClientId, files.Count, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var clientName = await clientRepository.GetClientNameAsync(ClientId, ct);
                    var processName = await clientCompiledRepository.GetClientCompiledProcessNameAsync(request.ProcessId, ClientId, ct);

                    if (clientName is null || processName is null)
                    {
                        return new ClientSowSaveResponseDto();
                    }

                    var savedPaths = new List<string>();
                    string? oldPath = null;
                    var sowIds = new List<int>();

                    try
                    {
                        if (isCreated)
                        {
                            var rows = new List<ClientSow>();

                            foreach (var file in files)
                            {
                                var storedPath = await fileStorage.SaveAsync(SowFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                // Typed overload: the request may be a derived form model.
                                var sow = mapper.Map<ClientSowRequestDto, ClientSow>(request);
                                sow.ClientId = ClientId;
                                sow.ClientName = clientName;
                                sow.ProcessName = processName;
                                sow.SowName = file.FileName;
                                sow.SowPath = storedPath;
                                sow.Active = 1;
                                sow.CreatedById = UserID;
                                sow.CreatedByName = Username;
                                sow.CreatedDate = DateTime.Now;

                                await repository.AddClientSowAsync(sow, ct);
                                rows.Add(sow);
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            sowIds = rows.Select(r => r.SowId).ToList();

                            logger.LogInformation("STEP:[2] | {Operation} | SOW rows created. Count: {Count}", operationName, sowIds.Count);
                        }
                        else
                        {
                            var sow = await repository.GetTrackedClientSowByIdAsync(SowId, ClientId, activeOnly: false, ct);

                            if (sow is null)
                            {
                                return new ClientSowSaveResponseDto();
                            }

                            mapper.Map(request, sow);
                            sow.ClientId = ClientId;
                            sow.ClientName = clientName;
                            sow.ProcessName = processName;
                            sow.UpdatedById = UserID;
                            sow.UpdatedByName = Username;
                            sow.UpdatedDate = DateTime.Now;

                            var file = files.FirstOrDefault();

                            if (file is not null)
                            {
                                var storedPath = await fileStorage.SaveAsync(SowFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                oldPath = sow.SowPath;
                                sow.SowName = file.FileName;
                                sow.SowPath = storedPath;
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            sowIds.Add(sow.SowId);

                            logger.LogInformation("STEP:[2] | {Operation} | SOW updated. SowId: {SowId}", operationName, sow.SowId);
                        }
                    }
                    catch
                    {
                        // Don't leave orphan files if the DB save failed.
                        foreach (var path in savedPaths)
                        {
                            fileStorage.Delete(path);
                        }
                        throw;
                    }

                    // Replaced file is removed only after the new one is committed.
                    if (oldPath is not null)
                    {
                        fileStorage.Delete(oldPath);
                    }

                    return new ClientSowSaveResponseDto { SowIds = sowIds, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.SowIds.Count == 0)
                    {
                        return ServiceResultInfo<ClientSowSaveResponseDto>
                            .ErrorResult("Client, process or SOW not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSowSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "SOW added successfully." : "SOW updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { SowId, ClientId, request.ProcessId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSowResponseDto>> GetClientSowByIdAsync(int sowId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientSowResponseDto>(
                dbCall: ct => (repository.GetClientSowByIdAsync(sowId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientSowResponseDto>
                            .ErrorResult("SOW not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSowResponseDto>
                        .SuccessResult("SOW retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientSowByIdAsync),
                logContext: new { SowId = sowId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientSowResponseDto>>> GetClientSowByClientIdAsync(int clientId, int? processId = null, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientSowsAsync(clientId, processId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientSowResponseDto>>
                    .SuccessResult("SOWs retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientSowByClientIdAsync),
                logContext: new { ClientId = clientId, ProcessId = processId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSowDeleteResponseDto>> ClientSowDeleteAsync(int sowId, int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientSowDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var sow = await repository.GetTrackedClientSowByIdAsync(sowId, clientId, activeOnly: true, ct);

                    if (sow is null)
                    {
                        return new ClientSowDeleteResponseDto { SowId = 0 };
                    }

                    // Soft delete: the row and the PDF are kept.
                    sow.Active = 0;
                    sow.UpdatedById = userId;
                    sow.UpdatedByName = userName.Trim();
                    sow.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | SOW deactivated. SowId: {SowId}, AffectedRows: {AffectedRows}",
                        operationName, sow.SowId, affectedRows);

                    return new ClientSowDeleteResponseDto { SowId = sow.SowId };
                },
                resultHandler: data =>
                {
                    if (data.SowId <= 0)
                    {
                        return ServiceResultInfo<ClientSowDeleteResponseDto>
                            .ErrorResult("SOW not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSowDeleteResponseDto>
                        .SuccessResult("SOW deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { SowId = sowId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientFileStreamDto>> GetClientSowFileAsync(int sowId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientFileStreamDto>(
                dbCall: async ct =>
                {
                    var sow = await repository.GetClientSowByIdAsync(sowId, ct);

                    if (sow?.SowPath is null)
                    {
                        return null!;
                    }

                    var stream = fileStorage.OpenRead(sow.SowPath);

                    if (stream is null)
                    {
                        return null!;
                    }

                    return new ClientFileStreamDto
                    {
                        Content = stream,
                        FileName = sow.SowName ?? $"SOW_{sow.SowId}.pdf"
                    };
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientFileStreamDto>
                            .ErrorResult("SOW file not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientFileStreamDto>
                        .SuccessResult("SOW file retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientSowFileAsync),
                logContext: new { SowId = sowId },
                cancellationToken: cancellationToken);
        }
    }
}
