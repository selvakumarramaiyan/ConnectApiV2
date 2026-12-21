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
    public class ClientSopService(IClientSopRepository repository,IClientRepository clientRepository, IFileStorageService fileStorage, IUnitOfWork unitOfWork, ILogger<ClientSopService> logger, IMapper mapper) : IClientSopService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<ClientSopResponseDto>>> GetGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, CancellationToken cancellationToken = default)
        {
            const string operationName = "GetClientSopGridAsync";

            logger.LogInformation(
                "STEP:[1] | {Operation} | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
                operationName, clientId, page, pageSize);

            if (clientId <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientSopResponseDto>>
                    .ErrorResult(
                        "Invalid client ID.",
                        HttpStatusCode.BadRequest);
            }

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 1000);

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            if (search?.Length > 200)
            {
                return ServiceResultInfo<PagedResponseDto<ClientSopResponseDto>>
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

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetGridAsync(
                    clientId,
                    page,
                    pageSize,
                    search,
                    sortBy,
                    sortDirection,
                    includeInactive,
                    ct),

                resultHandler: data =>
                    ServiceResultInfo<PagedResponseDto<ClientSopResponseDto>>
                        .SuccessResult(
                            "SOP grid retrieved successfully.",
                            data),

                logger: logger,

                operationName: operationName,

                logContext: new
                {
                    ClientId = clientId,
                    Page = page,
                    PageSize = pageSize,
                    IncludeInactive = includeInactive
                },

                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSopSaveResponseDto>> ClientSopUpsertAsync(ClientSopRequestDto request, IReadOnlyList<ClientFileDto> files, int clientId ,int sopId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientSopUpsertAsync);

            string sopFolder = "SOP_PDF";

            bool isCreated = sopId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. SopId: {SopId}, ClientId: {ClientId}, Files: {FileCount}, IsCreated: {IsCreated}",
                operationName, sopId,clientId, files.Count, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var clientName = await clientRepository.GetClientNameAsync(
                        clientId, ct);

                    if (clientName is null)
                    {
                        return new ClientSopSaveResponseDto();
                    }

                    var savedPaths = new List<string>();
                    string? oldPath = null;

                    var sopIds = new List<int>();

                    try
                    {
                        if (isCreated)
                        {
                            if (files.Count == 0)
                            {
                                return new ClientSopSaveResponseDto();
                            }

                            var rows = new List<ClientSop>();

                            foreach (var file in files)
                            {
                                var storedPath = await fileStorage.SaveAsync(
                                    sopFolder,
                                    $"{Guid.NewGuid():N}.pdf",
                                    file.Content,
                                    ct);

                                savedPaths.Add(storedPath);

                                var sop = mapper.Map<ClientSop>(request);

                                // Activity is optional.
                                if (!sop.ActivityId.HasValue)
                                {
                                    sop.ActivityName = null;
                                }

                                sop.ClientName = clientName;
                                sop.ClientId = clientId;
                                sop.SopName = file.FileName;
                                sop.SopPath = storedPath;

                                sop.Active = 1;

                                sop.CreatedById = userId;
                                sop.CreatedByName = userName;
                                sop.CreatedDate = DateTime.Now;

                                await repository.AddClientSopAsync(sop, ct);

                                rows.Add(sop);
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            sopIds = rows.Select(x => x.SopId).ToList();

                            logger.LogInformation(
                                "STEP:[2] | {Operation} | SOP rows created. Count: {Count}",
                                operationName, sopIds.Count);
                        }
                        else
                        {
                            var sop = await repository.GetTrackedClientSopByIdAsync(
                                sopId,
                                clientId,
                                request.ActivityId,
                                activeOnly: false,
                                ct);

                            if (sop is null)
                            {
                                return new ClientSopSaveResponseDto();
                            }

                            mapper.Map(request, sop);

                            sop.ClientName = clientName;
                            sop.ClientId = clientId;
                            sop.UpdatedById = userId;
                            sop.UpdatedByName = userName;
                            sop.UpdatedDate = DateTime.Now;

                            var file = files.FirstOrDefault();

                            if (file is not null)
                            {
                                var storedPath = await fileStorage.SaveAsync(
                                    sopFolder,
                                    $"{Guid.NewGuid():N}.pdf",
                                    file.Content,
                                    ct);

                                savedPaths.Add(storedPath);

                                oldPath = sop.SopPath;

                                sop.SopName = file.FileName;
                                sop.SopPath = storedPath;
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            sopIds.Add(sop.SopId);

                            logger.LogInformation(
                                "STEP:[2] | {Operation} | SOP updated. SopId: {SopId}",
                                operationName, sop.SopId);
                        }
                    }
                    catch
                    {
                        // Remove newly saved files if database operation fails.
                        foreach (var path in savedPaths)
                        {
                            fileStorage.Delete(path);
                        }

                        throw;
                    }

                    // Delete old file only after successful database commit.
                    if (oldPath is not null)
                    {
                        fileStorage.Delete(oldPath);
                    }

                    return new ClientSopSaveResponseDto
                    {
                        SopIds = sopIds,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    if (data.SopIds.Count == 0)
                    {
                        return ServiceResultInfo<ClientSopSaveResponseDto>
                            .ErrorResult(
                                "Client or SOP not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSopSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated
                                ? "SOP added successfully."
                                : "SOP updated successfully.",
                            data,
                            data.IsCreated
                                ? HttpStatusCode.Created
                                : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { SopId = sopId, clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSopResponseDto>> GetClientSopByIdAsync(int sopId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientSopResponseDto>(
                dbCall: ct => repository.GetClientSopByIdAsync(sopId, ct)!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientSopResponseDto>
                            .ErrorResult(
                                "SOP not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSopResponseDto>
                        .SuccessResult(
                            "SOP retrieved successfully.",
                            data);
                },
                logger: logger,
                operationName: nameof(GetClientSopByIdAsync),
                logContext: new { SopId = sopId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientSopResponseDto>>> GetClientSopByClientIdAsync(int clientId, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientSopsAsync(
                    clientId, includeInactive, ct),
                resultHandler: data =>
                    ServiceResultInfo<List<ClientSopResponseDto>>
                        .SuccessResult(
                            "SOPs retrieved successfully.",
                            data),
                logger: logger,
                operationName: nameof(GetClientSopByClientIdAsync),
                logContext: new
                {
                    ClientId = clientId,
                    IncludeInactive = includeInactive
                },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientSopDeleteResponseDto>> ClientSopDeleteAsync(int sopId, int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientSopDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var sop = await repository.GetTrackedClientSopByIdAsync(
                        sopId,
                        clientId,
                        activityId: null,
                        activeOnly: true,
                        ct);

                    if (sop is null)
                    {
                        return new ClientSopDeleteResponseDto
                        {
                            SopId = 0
                        };
                    }

                    // Soft delete. Keep the physical PDF.
                    sop.Active = 0;

                    sop.UpdatedById = userId;
                    sop.UpdatedByName = userName.Trim();
                    sop.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | SOP deactivated. SopId: {SopId}, AffectedRows: {AffectedRows}",
                        operationName, sop.SopId, affectedRows);

                    return new ClientSopDeleteResponseDto
                    {
                        SopId = sop.SopId
                    };
                },
                resultHandler: data =>
                {
                    if (data.SopId <= 0)
                    {
                        return ServiceResultInfo<ClientSopDeleteResponseDto>
                            .ErrorResult(
                                "SOP not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientSopDeleteResponseDto>
                        .SuccessResult(
                            "SOP deleted successfully.",
                            data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { SopId = sopId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientFileStreamDto>> GetClientSopFileAsync(int sopId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientFileStreamDto>(
                dbCall: async ct =>
                {
                    var sop = await repository.GetClientSopByIdAsync(sopId, ct);

                    if (sop?.SopPath is null)
                    {
                        return null!;
                    }

                    var stream = fileStorage.OpenRead(sop.SopPath);

                    if (stream is null)
                    {
                        return null!;
                    }

                    return new ClientFileStreamDto
                    {
                        Content = stream,
                        FileName = sop.SopName ?? $"SOP_{sop.SopId}.pdf"
                    };
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientFileStreamDto>
                            .ErrorResult(
                                "SOP file not found.",
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientFileStreamDto>
                        .SuccessResult(
                            "SOP file retrieved successfully.",
                            data);
                },
                logger: logger,
                operationName: nameof(GetClientSopFileAsync),
                logContext: new { SopId = sopId },
                cancellationToken: cancellationToken);
        }
    }
}
