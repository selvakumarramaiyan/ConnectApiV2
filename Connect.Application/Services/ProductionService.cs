using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services
{
    public sealed class ProductionService(IProductionRepository repository, ILogger<ProductionService> logger) : IProductionService
    {
        public async Task<ServiceResultInfo<PagedResponseDto<ProductionListResponseDto>>> GetGridAsync(ProductionListRequestDto request, int actorUserId, string roleId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            logger.LogInformation(
                "STEP:[2] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | RoleId: {RoleId} | Business operation started",
                operationName,
                actorUserId,
                request.ClientId,
                roleId);

            var result = await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => repository.GetGridAsync(
                    request,
                    actorUserId,
                    roleId,
                    page,
                    pageSize,
                    ct),
                resultHandler: data =>
                    ServiceResultInfo<PagedResponseDto<ProductionListResponseDto>>.SuccessResult(
                        "Production records retrieved successfully.",
                        data,
                        HttpStatusCode.OK),
                logger: logger,
                operationName: operationName,
                logContext: new
                {
                    request.ClientId,
                    actorUserId,
                    roleId,
                    page,
                    pageSize
                },
                cancellationToken: cancellationToken);

            logger.LogInformation(
                "STEP:[5] | Method: {Method} | UserId: {UserId} | ClientId: {ClientId} | Business operation completed",
                operationName,
                actorUserId,
                request.ClientId);

            return result;
        }
    }
}
