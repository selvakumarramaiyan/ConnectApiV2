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
    public class TechnicalSkillsProcessService(ITechnicalSkillsProcessRepository processRepository,
        IUnitOfWork unitOfWork,
        ILogger<TechnicalSkillsProcessService> logger) : ITechnicalSkillsProcessService
    {
        public async Task<ServiceResultInfo<List<TechnicalSkillsProcessResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | Fetching training processes");
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<List<TechnicalSkillsProcessResponseDto>>(
                dbCall: ct => processRepository.GetAllAsync(ct),
                resultHandler: rows => ServiceResultInfo<List<TechnicalSkillsProcessResponseDto>>.SuccessResult(
                    "Training processes retrieved successfully.", rows),
                logger: logger,
                operationName: nameof(GetAllAsync),
                logContext: new { traceId = System.Diagnostics.Activity.Current?.TraceId.ToString() },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<TechnicalSkillsProcessResponseDto>> GetByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | VId: {VId}", vId);

            if (vId <= 0)
                return ServiceResultInfo<TechnicalSkillsProcessResponseDto>.ErrorResult("A valid process ID is required.");

            var process = await processRepository.GetByIdAsync(vId, cancellationToken);

            if (process is null)
                return ServiceResultInfo<TechnicalSkillsProcessResponseDto>.ErrorResult("Training process not found.", HttpStatusCode.NotFound);

            return ServiceResultInfo<TechnicalSkillsProcessResponseDto>.SuccessResult("Training process retrieved successfully.", process);
        }

        public async Task<ServiceResultInfo<TechnicalSkillsProcessResponseDto>> SaveAsync(TechnicalSkillsProcessRequestDto request,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | SaveAsync | VId: {VId}", request.VId);

            var training = request.Training.Trim();
            var isAdd = request.VId == 0;
            TechnicalSkillsMenuListMaster entity;
            if (isAdd)
            {
                entity = new TechnicalSkillsMenuListMaster
                {
                    ModuleId = 0,
                    OrderId = 0,
                    Active = 1
                };
            }
            else
            {
                var current = await processRepository.GetTrackedAsync(request.VId, cancellationToken);
                if (current is null || current.Active is null or 0)
                    return ServiceResultInfo<TechnicalSkillsProcessResponseDto>.ErrorResult(
                        "Active training process not found.", HttpStatusCode.NotFound);

                entity = current;
            }

            entity.Training = training;

            if (isAdd)
                await processRepository.AddAsync(entity, cancellationToken);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            var saved = await processRepository.GetByIdAsync(entity.VId, cancellationToken);
            if (saved is null)
                return ServiceResultInfo<TechnicalSkillsProcessResponseDto>.ErrorResult(
                    "Saved record unavailable. Refresh before retrying.", HttpStatusCode.InternalServerError);

            logger.LogInformation("STEP:[5] | SaveAsync | VId: {VId} | Created: {Created}", entity.VId, isAdd);
            return ServiceResultInfo<TechnicalSkillsProcessResponseDto>.SuccessResult(
                isAdd ? "Training process created successfully." : "Training process updated successfully.",
                saved, isAdd ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<bool>> DeleteAsync(int vId, CancellationToken cancellationToken = default)
        {
            if (vId <= 0)
                return ServiceResultInfo<bool>.ErrorResult("A valid process ID is required.");

            var entity = await processRepository.GetTrackedAsync(vId, cancellationToken);
            if (entity is null)
                return ServiceResultInfo<bool>.ErrorResult("Training process not found.", HttpStatusCode.NotFound);

            if (entity.Active != 0)
            {
                entity.Active = 0;
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }

            logger.LogInformation("STEP:[5] | DeleteAsync | VId: {VId}", vId);
            return ServiceResultInfo<bool>.SuccessResult("Training process deleted successfully.", true);
        }
    }
}
