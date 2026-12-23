using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Net;

namespace Connect.Application.Services.LearnHub;

public sealed class TechnicalSkillsSubmoduleService(
    ITechnicalSkillsSubmoduleRepository repository,
    ILogger<TechnicalSkillsSubmoduleService> logger)
    : ITechnicalSkillsSubmoduleService
{
    public Task<ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>> GetByIdAsync(
        int vId, int actorUserId, CancellationToken cancellationToken)
        => RunAsync<TechnicalSkillsSubmoduleResponseDto>(nameof(GetByIdAsync), actorUserId, vId, async ct =>
        {
            if (vId <= 0)
                return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.ErrorResult("A positive submodule ID is required.");

            var row = await repository.GetByIdAsync(vId, actorUserId, ct);
            return row is null
                ? ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.ErrorResult("Submodule not found.", HttpStatusCode.NotFound)
                : ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.SuccessResult("Submodule retrieved successfully.", row);
        }, cancellationToken);

    public Task<ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>> SaveAsync(
        TechnicalSkillsSubmoduleRequestDto request, int actorUserId, CancellationToken cancellationToken)
        => RunAsync<TechnicalSkillsSubmoduleResponseDto>(nameof(SaveAsync), actorUserId, request?.VId, async ct =>
        {
            if (request is null || request.VId < 0 || request.ProcessId <= 0 || request.ModuleVId <= 0)
                return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.ErrorResult("Check the submodule, process and module IDs.");

            if (string.IsNullOrWhiteSpace(request.Training) || request.Training.Length > 100)
                return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.ErrorResult("Enter a submodule name of up to 100 characters.");

            request.Training = request.Training.Trim();
            var create = request.VId == 0;
            int savedId;
            try
            {
                savedId = await repository.SaveAsync(request, actorUserId, ct);
            }
            catch (SubmoduleSaveException ex)
            {
                return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.ErrorResult(
                    ex.Message, ex.MissingRecord ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest);
            }

            var row = await repository.GetByIdAsync(savedId, actorUserId, ct);
            if (row is null)
                return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.ErrorResult(
                    $"Submodule {savedId} was saved but could not be reloaded. Refresh the grid before retrying.",
                    HttpStatusCode.InternalServerError);

            return ServiceResultInfo<TechnicalSkillsSubmoduleResponseDto>.SuccessResult(
                create ? "Submodule created successfully." : "Submodule renamed successfully.",
                row, create ? HttpStatusCode.Created : HttpStatusCode.OK);
        }, cancellationToken);

    public Task<ServiceResultInfo<bool>> DeleteAsync(
        int vId, int actorUserId, CancellationToken cancellationToken)
        => RunAsync<bool>(nameof(DeleteAsync), actorUserId, vId, async ct =>
        {
            if (vId <= 0)
                return ServiceResultInfo<bool>.ErrorResult("A positive submodule ID is required.");

            return await repository.DeleteAsync(vId, actorUserId, ct)
                ? ServiceResultInfo<bool>.SuccessResult("Submodule deactivated successfully.", true)
                : ServiceResultInfo<bool>.ErrorResult("Active submodule not found.", HttpStatusCode.NotFound);
        }, cancellationToken);

    private async Task<ServiceResultInfo<T>> RunAsync<T>(
        string method, int actorUserId, int? vId,
        Func<CancellationToken, Task<ServiceResultInfo<T>>> operation, CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();
        logger.LogInformation("STEP:[2] | {Method} | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
            method, actorUserId, traceId, vId);
        cancellationToken.ThrowIfCancellationRequested();
        var response = actorUserId <= 0
            ? ServiceResultInfo<T>.ErrorResult("Authentication required.", HttpStatusCode.Unauthorized)
            : await operation(cancellationToken);
        logger.Log(response.Success ? LogLevel.Information : LogLevel.Warning,
            "STEP:[5] | {Method} | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId} | Status: {Status}",
            method, actorUserId, traceId, vId, (int)response.StatusCode);
        return response;
    }
}
