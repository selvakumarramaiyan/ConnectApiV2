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
        ILogger<TechnicalSkillsModuleService> logger) : ITechnicalSkillsModuleService
    {
        public async Task<ServiceResultInfo<List<TechnicalSkillsModuleResponseDto>>> GetAllAsync(int? processId = null,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | ProcessId: {ProcessId}", processId);

            if (processId.HasValue && processId.Value <= 0)
                return ServiceResultInfo<List<TechnicalSkillsModuleResponseDto>>.ErrorResult("A valid Process ID is required.");

            var modules = await moduleRepository.GetAllAsync(processId, cancellationToken);

            logger.LogInformation("STEP:[2] | GetAllAsync | Count: {Count}", modules.Count);
            return ServiceResultInfo<List<TechnicalSkillsModuleResponseDto>>.SuccessResult("Training modules retrieved successfully.", modules);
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
            logger.LogInformation("STEP:[1] | SaveAsync | VId: {VId}, ProcessId: {ProcessId}", request?.VId, request?.ProcessTraining);

            if (request is null)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Module details are required.");

            if (request.VId < 0)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Module ID cannot be negative.");

            if (request.ProcessTraining <= 0)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Please select a valid Process.");

            if (string.IsNullOrWhiteSpace(request.Training))
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Module Name is required.");

            var training = request.Training.Trim();

            if (training.Length > 100)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Module Name cannot exceed 100 characters.");

            var process = await processRepository.GetByIdAsync(request.ProcessTraining, cancellationToken);

            if (process is null || process.Active != 1)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Active Training Process not found.", HttpStatusCode.NotFound);

            var isAdd = request.VId == 0;

            logger.LogInformation("STEP:[2] | SaveAsync | Mode: {Mode}, ProcessId: {ProcessId}",
                isAdd ? "Add" : "Update", request.ProcessTraining);

            var module = isAdd
                ? await moduleRepository.AddAsync(request.ProcessTraining, training, cancellationToken)
                : await moduleRepository.UpdateAsync(request.VId, request.ProcessTraining, training, cancellationToken);

            if (module is null)
                return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.ErrorResult("Active Training Module not found.", HttpStatusCode.NotFound);

            logger.LogInformation("STEP:[3] | SaveAsync | Completed. VId: {VId}, Mode: {Mode}",
                module.VId, isAdd ? "Add" : "Update");

            return ServiceResultInfo<TechnicalSkillsModuleResponseDto>.SuccessResult(
                isAdd ? "Training module created successfully." : "Training module updated successfully.",
                module, isAdd ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<bool>> DeleteAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | VId: {VId}", vId);

            if (vId <= 0)
                return ServiceResultInfo<bool>.ErrorResult("A valid Module ID is required.");

            var deleted = await moduleRepository.DeleteAsync(vId, cancellationToken);

            if (!deleted)
                return ServiceResultInfo<bool>.ErrorResult("Training module not found.", HttpStatusCode.NotFound);

            logger.LogInformation("STEP:[2] | DeleteAsync | Completed. VId: {VId}", vId);
            return ServiceResultInfo<bool>.SuccessResult("Training module deleted successfully.", true);
        }
    }
}
