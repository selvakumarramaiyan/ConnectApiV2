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
using System.Numerics;

namespace Connect.Application.Services
{
    public class ClientMsaService(IClientMsaRepository repository, IClientRepository clientRepository,IFileStorageService fileStorage, IUnitOfWork unitOfWork, ILogger<ClientMsaService> logger, IMapper mapper) : IClientMsaService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<ClientMsaResponseDto>>> GetGridAsync(
    int clientId,
    int page,
    int pageSize,
    string? search,
    string? sortBy,
    string? sortDirection,
    bool includeInactive,
    CancellationToken cancellationToken = default)
        {
            const string operationName = "GetClientMsaGridAsync";

            logger.LogInformation(
                "STEP:[1] | {Operation} | ClientId: {ClientId}, Page: {Page}, PageSize: {PageSize}",
                operationName, clientId, page, pageSize);

            if (clientId <= 0)
            {
                return ServiceResultInfo<PagedResponseDto<ClientMsaResponseDto>>
                    .ErrorResult("Invalid client ID.", HttpStatusCode.BadRequest);
            }

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 1000);

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            sortDirection = string.Equals(
                sortDirection,
                "DESC",
                StringComparison.OrdinalIgnoreCase)
                    ? "DESC"
                    : "ASC";

            logger.LogInformation(
                "STEP:[2] | {Operation} | Validation completed. Page: {Page}, PageSize: {PageSize}",
                operationName, page, pageSize);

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
                    ServiceResultInfo<PagedResponseDto<ClientMsaResponseDto>>
                        .SuccessResult("MSA grid retrieved successfully.", data),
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
        public async Task<ServiceResultInfo<ClientMsaSaveResponseDto>> ClientMsaUpsertAsync(ClientMsaRequestDto request, IReadOnlyList<ClientFileDto> files, int ClientId, int MsaId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientMsaUpsertAsync);
            string MsaFolder = "MSA_PDF";
            bool isCreated = MsaId == 0;

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. MsaId: {MsaId}, ClientId: {ClientId}, Files: {FileCount}, IsCreated: {IsCreated}",
                operationName, MsaId, ClientId, files.Count, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var clientName = await clientRepository.GetClientNameAsync(ClientId, ct);

                    if (clientName is null)
                    {
                        return new ClientMsaSaveResponseDto();
                    }

                    var savedPaths = new List<string>();
                    string? oldPath = null;
                    var msaIds = new List<int>();

                    try
                    {
                        if (isCreated)
                        {
                            var rows = new List<ClientMsa>();

                            foreach (var file in files)
                            {
                                var storedPath = await fileStorage.SaveAsync(MsaFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                // Typed overload: the request may be a derived form model.
                                var msa = mapper.Map<ClientMsaRequestDto, ClientMsa>(request);

                                msa.ClientName = clientName;
                                msa.ClientId = ClientId;
                                msa.MsaName = file.FileName;
                                msa.MsaPath = storedPath;
                                msa.Active = 1;
                                msa.CreatedById = userId;
                                msa.CreatedByName = userName;
                                msa.CreatedDate = DateTime.Now;

                                await repository.AddClientMsaAsync(msa, ct);
                                rows.Add(msa);
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            msaIds = rows.Select(r => r.MsaId).ToList();

                            logger.LogInformation("STEP:[2] | {Operation} | MSA rows created. Count: {Count}", operationName, msaIds.Count);
                        }
                        else
                        {
                            var msa = await repository.GetTrackedClientMsaByIdAsync(MsaId, ClientId, activeOnly: false, ct);

                            if (msa is null)
                            {
                                return new ClientMsaSaveResponseDto();
                            }

                            mapper.Map(request, msa);

                            msa.ClientName = clientName;
                            msa.ClientId = ClientId;
                            msa.UpdatedById = userId;
                            msa.UpdatedByName = userName;
                            msa.UpdatedDate = DateTime.Now;

                            var file = files.FirstOrDefault();

                            if (file is not null)
                            {
                                var storedPath = await fileStorage.SaveAsync(MsaFolder, $"{Guid.NewGuid():N}.pdf", file.Content, ct);
                                savedPaths.Add(storedPath);

                                oldPath = msa.MsaPath;
                                msa.MsaName = file.FileName;
                                msa.MsaPath = storedPath;
                            }

                            await unitOfWork.SaveChangesAsync(ct);

                            msaIds.Add(msa.MsaId);

                            logger.LogInformation("STEP:[2] | {Operation} | MSA updated. MsaId: {MsaId}", operationName, msa.MsaId);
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

                    return new ClientMsaSaveResponseDto { MsaIds = msaIds, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.MsaIds.Count == 0)
                    {
                        return ServiceResultInfo<ClientMsaSaveResponseDto>
                            .ErrorResult("Client or MSA not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientMsaSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "MSA added successfully." : "MSA updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { MsaId, ClientId, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientMsaResponseDto>> GetClientMsaByIdAsync(int msaId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientMsaResponseDto>(
                dbCall: ct => (repository.GetClientMsaByIdAsync(msaId, ct))!,
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientMsaResponseDto>
                            .ErrorResult("MSA not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientMsaResponseDto>
                        .SuccessResult("MSA retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientMsaByIdAsync),
                logContext: new { MsaId = msaId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<List<ClientMsaResponseDto>>> GetClientMsaByClientIdAsync(int clientId, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetClientMsasAsync(clientId, includeInactive, ct),
                resultHandler: data => ServiceResultInfo<List<ClientMsaResponseDto>>
                    .SuccessResult("MSAs retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetClientMsaByClientIdAsync),
                logContext: new { ClientId = clientId, IncludeInactive = includeInactive },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientMsaDeleteResponseDto>> ClientMsaDeleteAsync(int msaId, int clientId, int userId, string userName, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(ClientMsaDeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var msa = await repository.GetTrackedClientMsaByIdAsync(msaId, clientId, activeOnly: true, ct);

                    if (msa is null)
                    {
                        return new ClientMsaDeleteResponseDto { MsaId = 0 };
                    }

                    // Soft delete: the row and the PDF are kept.
                    msa.Active = 0;
                    msa.UpdatedById = userId;
                    msa.UpdatedByName = userName.Trim();
                    msa.UpdatedDate = DateTime.Now;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | MSA deactivated. MsaId: {MsaId}, AffectedRows: {AffectedRows}",
                        operationName, msa.MsaId, affectedRows);

                    return new ClientMsaDeleteResponseDto { MsaId = msa.MsaId };
                },
                resultHandler: data =>
                {
                    if (data.MsaId <= 0)
                    {
                        return ServiceResultInfo<ClientMsaDeleteResponseDto>
                            .ErrorResult("MSA not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientMsaDeleteResponseDto>
                        .SuccessResult("MSA deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { MsaId = msaId, ClientId = clientId },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<ClientFileStreamDto>> GetClientMsaFileAsync(int msaId, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<ClientFileStreamDto>(
                dbCall: async ct =>
                {
                    var msa = await repository.GetClientMsaByIdAsync(msaId, ct);

                    if (msa?.MsaPath is null)
                    {
                        return null!;
                    }

                    var stream = fileStorage.OpenRead(msa.MsaPath);

                    if (stream is null)
                    {
                        return null!;
                    }

                    return new ClientFileStreamDto
                    {
                        Content = stream,
                        FileName = msa.MsaName ?? $"MSA_{msa.MsaId}.pdf"
                    };
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<ClientFileStreamDto>
                            .ErrorResult("MSA file not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<ClientFileStreamDto>
                        .SuccessResult("MSA file retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetClientMsaFileAsync),
                logContext: new { MsaId = msaId },
                cancellationToken: cancellationToken);
        }
    }
}
