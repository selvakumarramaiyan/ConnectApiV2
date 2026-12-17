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
    public class UserClientAssignService( IUserClientAssignRepository repository, IUnitOfWork unitOfWork, IClientRepository clientRepository, IMapper mapper, ILogger<UserClientAssignService> logger) : IUserClientAssignService
    {
        // GetAllAsync: fill names inside dbCall
        public async Task<ServiceResultInfo<List<UserClientAssignResponseDto>>> GetAllAsync(int? userId, int? clientId, bool? active, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var items = await repository.GetAllAsync(userId, clientId, active, ct);
                  //  await FillClientNamesAsync(items, ct);
                    return items;
                },
                resultHandler: data => ServiceResultInfo<List<UserClientAssignResponseDto>>
                    .SuccessResult("Records retrieved successfully.", data),
                logger: logger,
                operationName: nameof(GetAllAsync),
                logContext: new { userId, active },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<UserClientAssignResponseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<UserClientAssignResponseDto>(
                dbCall: async ct =>
                {
                    var item = await repository.GetByIdAsync(id, ct);

                    if (item is not null)
                        await FillClientNamesAsync(new[] { item }, ct);

                    return item!;
                },
                resultHandler: data =>
                {
                    if (data is null)
                    {
                        return ServiceResultInfo<UserClientAssignResponseDto>
                            .ErrorResult("Record not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<UserClientAssignResponseDto>
                        .SuccessResult("Record retrieved successfully.", data);
                },
                logger: logger,
                operationName: nameof(GetByIdAsync),
                logContext: new { Id = id },
                cancellationToken: cancellationToken);
        }           
        public async Task<ServiceResultInfo<UserClientAssignSaveResponseDto>> UpsertAsync( UserClientsAssignRequestDto request, string actorUsername, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(UpsertAsync);

            bool isCreated = request.Id == 0;
            var clientIds = NormalizeClientIds(request.ClientId);

            logger.LogInformation(
                "STEP:[1] | {Operation} | Request received. Id: {Id}, IsCreated: {IsCreated}, UserId: {UserId}, ClientIds: {ClientIds}",
                operationName, request.Id, isCreated, request.UserId, clientIds);

            if (clientIds is null)
            {
                return ServiceResultInfo<UserClientAssignSaveResponseDto>.ErrorResult(
                    "ClientId must be a comma-separated list of valid client ids, e.g. 1,5,9.",
                    HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    // One active row per user
                    if (await repository.ExistsAsync(request.UserId, isCreated ? null : request.Id, ct))
                    {
                        return new UserClientAssignSaveResponseDto { IsDuplicate = true };
                    }

                    UserClientAssign? entity;

                    if (isCreated)
                    {
                        entity = mapper.Map<UserClientAssign>(request);
                        entity.ClientId = clientIds;
                        entity.Active = true;
                        entity.CreatedBy = actorUsername;
                        entity.CreatedDate = DateTime.Now;

                        await repository.AddAsync(entity, ct);
                        logger.LogInformation("STEP:[2] | {Operation} | New record tracked.", operationName);
                    }
                    else
                    {
                        entity = await repository.GetTrackedByIdAsync(request.Id, activeOnly: true, ct);

                        if (entity is null)
                        {
                            return new UserClientAssignSaveResponseDto { Id = 0 };
                        }

                        mapper.Map(request, entity);
                        entity.ClientId = clientIds;
                        logger.LogInformation("STEP:[2] | {Operation} | Existing record updated.", operationName);
                    }

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[3] | {Operation} | Save completed. Id: {Id}, AffectedRows: {AffectedRows}",
                        operationName, entity.Cid, affectedRows);

                    return new UserClientAssignSaveResponseDto { Id = entity.Cid, IsCreated = isCreated };
                },
                resultHandler: data =>
                {
                    if (data.IsDuplicate)
                    {
                        return ServiceResultInfo<UserClientAssignSaveResponseDto>
                            .ErrorResult("This user already has an active client assignment. Update it instead.", HttpStatusCode.Conflict);
                    }

                    if (data.Id <= 0)
                    {
                        return ServiceResultInfo<UserClientAssignSaveResponseDto>
                            .ErrorResult("Record not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<UserClientAssignSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated ? "Record created successfully." : "Record updated successfully.",
                            data,
                            data.IsCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { request.Id, IsCreated = isCreated },
                cancellationToken: cancellationToken);
        }
        public async Task<ServiceResultInfo<UserClientAssignDeleteResponseDto>> DeleteAsync( int id, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    var entity = await repository.GetTrackedByIdAsync(id, activeOnly: true, ct);

                    if (entity is null)
                    {
                        return new UserClientAssignDeleteResponseDto { Id = 0 };
                    }

                    // Soft delete
                    entity.Active = false;

                    int affectedRows = await unitOfWork.SaveChangesAsync(ct);

                    logger.LogInformation(
                        "STEP:[1] | {Operation} | Record deactivated. Id: {Id}, AffectedRows: {AffectedRows}",
                        operationName, entity.Cid, affectedRows);

                    return new UserClientAssignDeleteResponseDto { Id = entity.Cid };
                },
                resultHandler: data =>
                {
                    if (data.Id <= 0)
                    {
                        return ServiceResultInfo<UserClientAssignDeleteResponseDto>
                            .ErrorResult("Record not found.", HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<UserClientAssignDeleteResponseDto>
                        .SuccessResult("Record deleted successfully.", data);
                },
                logger: logger,
                operationName: operationName,
                logContext: new { Id = id },
                cancellationToken: cancellationToken);
        }


        //helper
        private static string? NormalizeClientIds(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv))
                return null;

            var ids = new SortedSet<int>();

            foreach (var part in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (!int.TryParse(part, out var id) || id <= 0)
                    return null;                       // any invalid value rejects the whole list

                ids.Add(id);                           // removes duplicates and sorts
            }

            return ids.Count == 0 ? null : string.Join(",", ids);
        }
        // Helper: one client lookup per call, then names are matched in memory
        private async Task FillClientNamesAsync(  IEnumerable<UserClientAssignResponseDto> items, CancellationToken ct)
        {
            var list = items.ToList();
            if (list.Count == 0) return;

            var clients = await clientRepository.GetAllAsync(ct);

            var names = clients
                .GroupBy(c => c.ClientId)
                .ToDictionary(
                    g => g.Key,
                    g => g.First().ClientName ?? string.Empty);

            foreach (var item in list)
            {
                item.Clients = ParseClientIds(item.ClientId)
                    .Distinct()
                    .Select(id => new ClientInfoDto
                    {
                        Id = id,
                        Name = names.GetValueOrDefault(id, "Unknown client")
                    })
                    .ToList();
            }
        }
        private static IEnumerable<int> ParseClientIds(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv))
                return Enumerable.Empty<int>();

            return csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                      .Select(p => int.TryParse(p, out var id) ? id : 0)
                      .Where(id => id > 0)
                      .Distinct();
        }
    }
}
