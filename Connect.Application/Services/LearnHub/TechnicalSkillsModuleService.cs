using Connect.Application.Common.Helpers;
using Connect.Application.Interfaces;
using Connect.Domain.Entities.LearnHub;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub
{
    public class TechnicalSkillsModuleService(ITechnicalSkillsModuleRepository moduleRepository,
        ITechnicalSkillsProcessRepository processRepository,
        IUnitOfWork unitOfWork,
        ILogger<TechnicalSkillsModuleService> logger) : ITechnicalSkillsModuleService
    {
        public async Task<ServiceResultInfo<List<TechnicalSkillsModuleResponseDto>>> GetAllAsync(int? processId = null,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | ProcessId: {ProcessId}", processId);

            if (processId.HasValue && processId.Value <= 0)
                return ServiceResultInfo<List<TechnicalSkillsModuleResponseDto>>.ErrorResult("A valid Process ID is required.");

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<List<TechnicalSkillsModuleResponseDto>>(
                dbCall: ct => moduleRepository.GetAllAsync(processId, ct),
                resultHandler: rows => ServiceResultInfo<List<TechnicalSkillsModuleResponseDto>>.SuccessResult(
                    "Training modules retrieved successfully.", rows),
                logger: logger,
                operationName: nameof(GetAllAsync),
                logContext: new { processId, traceId = System.Diagnostics.Activity.Current?.TraceId.ToString() },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<TechnicalSkillsModuleResponseDto>> GetByIdAsync(int vId,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | VId: {VId}", vId);

            if (vId <= 0)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("A valid Module ID is required.");

            var module = await moduleRepository.GetByIdAsync(vId, cancellationToken);

            if (module is null)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Training module not found.", HttpStatusCode.NotFound);

            return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.SuccessResult("Training module retrieved successfully.", module);
        }

        public async Task<ServiceResultInfo<TechnicalSkillsModuleResponseDto>> SaveAsync(TechnicalSkillsModuleRequestDto request,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | SaveAsync | VId: {VId}, ProcessId: {ProcessId}", request.VId, request.ProcessTraining);

            var training = request.Training.Trim();
            var process = await processRepository.GetByIdAsync(request.ProcessTraining, cancellationToken);

            if (process is null || process.Active != 1)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Active Training Process not found.", HttpStatusCode.NotFound);

            var isAdd = request.VId == 0;
            TechnicalSkillsMenuListMaster entity;
            if (isAdd)
            {
                entity = new TechnicalSkillsMenuListMaster
                {
                    ModuleId = 0,
                    OrderId = 0,
                    Active = 1,
                    IsMail = 0,
                    IsCompleted = 0
                };
            }
            else
            {
                var current = await moduleRepository.GetTrackedAsync(request.VId, cancellationToken);
                if (current is null || current.Active is null or 0)
                    return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult(
                        "Active training module not found.", HttpStatusCode.NotFound);

                entity = current;
            }

            entity.Training = training;
            entity.ProcessTraining = request.ProcessTraining;
            entity.ParentId = request.ProcessTraining;

            if (isAdd)
                await moduleRepository.AddAsync(entity, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            var saved = await moduleRepository.GetByIdAsync(entity.VId, cancellationToken);
            if (saved is null)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult(
                    "Saved record unavailable. Refresh before retrying.", HttpStatusCode.InternalServerError);

            logger.LogInformation("STEP:[5] | SaveAsync | VId: {VId} | Created: {Created}", entity.VId, isAdd);
            return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.SuccessResult(
                isAdd ? "Training module created successfully." : "Training module updated successfully.",
                saved, isAdd ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<bool>> DeleteAsync(int vId, CancellationToken cancellationToken = default)
        {
            if (vId <= 0)
                return ServiceResultInfo<bool>.ErrorResult("A valid module ID is required.");

            var entity = await moduleRepository.GetTrackedAsync(vId, cancellationToken);
            if (entity is null)
                return ServiceResultInfo<bool>.ErrorResult("Training module not found.", HttpStatusCode.NotFound);

            if (entity.Active != 0)
            {
                entity.Active = 0;
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            logger.LogInformation("STEP:[5] | DeleteAsync | VId: {VId}", vId);
            return ServiceResultInfo<bool>.SuccessResult("Training module deleted successfully.", true);
        }
    }
}
