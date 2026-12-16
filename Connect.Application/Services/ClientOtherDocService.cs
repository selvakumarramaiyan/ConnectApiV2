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
    public class ClientOtherDocService(IClientOtherDocRepository repository, IClientRepository clientRepository, IFileStorageService fileStorage, IUnitOfWork unitOfWork, ILogger<ClientOtherDocService> logger, IMapper mapper) : IClientOtherDocService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<ClientOtherDocResponseDto>>> GetGridAsync(int clientId, int page, int pageSize, string? search, string? sortBy, string? sortDirection, bool includeInactive, CancellationToken cancellationToken = default)
        {
            const string operationName = "GetClientOtherDocGridAsync";

            logger.LogInformation(
                "STEP:[1] | {Operation} | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
                operationName, clientId, page, pageSize);

            if (clientId <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientOtherDocResponseDto>>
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
                return ServiceResultInfo<PagedResponseDto<ClientOtherDocResponseDto>>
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
                    ServiceResultInfo<PagedResponseDto<ClientOtherDocResponseDto>>
                        .SuccessResult(
                            "Other documents retrieved successfully.",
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
        public async Task<ServiceResultInfo<ClientOtherDocSaveResponseDto>> ClientOtherDocUpsertAsync(ClientOtherDocRequestDto request, IReadOnlyList<ClientFileDto> files,int ClientId, int OdsId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            string OtherDocsFolder = "OtherDocs_PDF";

            const string operationName = nameof(ClientOtherDocUpsertAsync);

            bool isCreated = OdsId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. OdsId: {OdsId}, ClientId: {ClientId}, Files: {FileCount}, IsCreated: {IsCreated}",
                operationName, OdsId, ClientId, files.Count, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var clientName = await clientRepository.GetClientNameAsync(ClientId, ct);

                    if (clientName is null)
                    {
                        return new ClientOtherDocSaveResponseDto();
                    }

                    var savedPaths = new List<string>();
                    string? oldPath = null;
                    var odsIds = new List<int>();

                    try
                    {
                        if (isCreated)
                        {
                            var rows = new List<ClientOtherDoc>();

                            foreach (var file in files)
                            {
                                var storedPath = await fileStorage.SaveAsync(OtherDocsFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                // Typed overload: the request may be a derived form model.
                                var doc = mapper.Map<ClientOtherDocRequestDto, ClientOtherDoc>(request);

                                doc.ClientName = clientName;
                                doc.ClientId = ClientId;
                                doc.OtherDocsName = file.FileName;
                                doc.OtherDocsPath = storedPath;
                                doc.Active = 1;
                                doc.CreatedById = userId;
                                doc.CreatedByName = userName;
                                doc.CreatedDate = DateTime.Now;

                                await repository.AddClientOtherDocAsync(doc, ct);
                                rows.Add(doc);
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            odsIds = rows.Select(r => r.OdsId).ToList();

                            logger.LogInformation("STEP:[2] | {Operation} | Other document rows created. Count: {Count}", operationName, odsIds.Count);
                        }
                        else
                        {
                            var doc = await repository.GetTrackedClientOtherDocByIdAsync(OdsId, ClientId, activeOnly: false, ct);

                            if (doc is null)
                            {
                                return new ClientOtherDocSaveResponseDto();
                            }

                            mapper.Map(request, doc);

                            doc.ClientName = clientName;
                            doc.ClientId = ClientId;
                            doc.UpdatedById = userId;
                            doc.UpdatedByName = userName;
                            doc.UpdatedDate = DateTime.Now;

                            var file = files.FirstOrDefault();

                            if (file is not null)
                            {
                                var storedPath = await fileStorage.SaveAsync(OtherDocsFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                oldPath = doc.OtherDocsPath;
                                doc.OtherDocsName = file.FileName;
                                doc.OtherDocsPath = storedPath;
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            odsIds.Add(doc.OdsId);

                            logger.LogInformation("STEP:[2] | {Operation} | Other document updated. OdsId: {OdsId}", operationName, doc.OdsId);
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

                    return new ClientOtherDocSaveResponseDto { OdsIds = odsIds, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.OdsIds.Count == 0)
                    {
                        return ServiceResultInfo<ClientOtherDocSaveResponseDto>
                            .ErrorResult("Client or document not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientOtherDocSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Other document added successfully." : "Other document updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { OdsId, ClientId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientOtherDocResponseDto>> GetClientOtherDocByIdAsync(int odsId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientOtherDocResponseDto>(
                dbCall: ct => (repository.GetClientOtherDocByIdAsync(odsId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientOtherDocResponseDto>
                            .ErrorResult("Other document not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientOtherDocResponseDto>
                        .SuccessResult("Other document retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientOtherDocByIdAsync),
                logContext: new { OdsId = odsId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientOtherDocResponseDto>>> GetClientOtherDocByClientIdAsync(int clientId, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientOtherDocsAsync(clientId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientOtherDocResponseDto>>
                    .SuccessResult("Other documents retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientOtherDocByClientIdAsync),
                logContext: new { ClientId = clientId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientOtherDocDeleteResponseDto>> ClientOtherDocDeleteAsync(int odsId, int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientOtherDocDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var doc = await repository.GetTrackedClientOtherDocByIdAsync(odsId, clientId, activeOnly: true, ct);

                    if (doc is null)
                    {
                        return new ClientOtherDocDeleteResponseDto { OdsId = 0 };
                    }

                    // Soft delete: the row and the file are kept.
                    doc.Active = 0;
                    doc.UpdatedById = userId;
                    doc.UpdatedByName = userName.Trim();
                    doc.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Other document deactivated. OdsId: {OdsId}, AffectedRows: {AffectedRows}",
                        operationName, doc.OdsId, affectedRows);

                    return new ClientOtherDocDeleteResponseDto { OdsId = doc.OdsId };
                },
                resultHandler: data =>
                {
                    if (data.OdsId <= 0)
                    {
                        return ServiceResultInfo<ClientOtherDocDeleteResponseDto>
                            .ErrorResult("Other document not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientOtherDocDeleteResponseDto>
                        .SuccessResult("Other document deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { OdsId = odsId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientFileStreamDto>> GetClientOtherDocFileAsync(int odsId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientFileStreamDto>(
                dbCall: async ct =>
                {
                    var doc = await repository.GetClientOtherDocByIdAsync(odsId, ct);

                    if (doc?.OtherDocsPath is null)
                    {
                        return null!;
                    }

                    var stream = fileStorage.OpenRead(doc.OtherDocsPath);

                    if (stream is null)
                    {
                        return null!;
                    }

                    return new ClientFileStreamDto
                    {
                        Content = stream,
                        FileName = doc.OtherDocsName ?? $"OtherDoc_{doc.OdsId}.pdf"
                    };
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientFileStreamDto>
                            .ErrorResult("Other document file not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientFileStreamDto>
                        .SuccessResult("Other document file retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientOtherDocFileAsync),
                logContext: new { OdsId = odsId },
                cancellationToken: cancellationToken);
        }

    }
}
