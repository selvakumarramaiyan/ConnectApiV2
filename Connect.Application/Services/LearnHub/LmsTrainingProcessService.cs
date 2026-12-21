using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub
{
    public class LmsTrainingProcessService(ILmsTrainingProcessRepository processRepository, ILogger<LmsTrainingProcessService> logger) : ILmsTrainingProcessService
    {
        public async Task<ServiceResultInfo<List<LmsTrainingProcessResponseDto>>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | Fetching training processes");
            var processes = await processRepository.GetAllAsync(cancellationToken);
            return ServiceResultInfo<List<LmsTrainingProcessResponseDto>>.SuccessResult("Training processes retrieved successfully.", processes);
        }

        public async Task<ServiceResultInfo<LmsTrainingProcessResponseDto>> GetByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | VId: {VId}", vId);

            if (vId <= 0)
                return ServiceResultInfo<LmsTrainingProcessResponseDto>.ErrorResult("A valid process ID is required.");

            var process = await processRepository.GetByIdAsync(vId, cancellationToken);

            if (process is null)
                return ServiceResultInfo<LmsTrainingProcessResponseDto>.ErrorResult("Training process not found.", HttpStatusCode.NotFound);

            return ServiceResultInfo<LmsTrainingProcessResponseDto>.SuccessResult("Training process retrieved successfully.", process);
        }

        public async Task<ServiceResultInfo<LmsTrainingProcessResponseDto>> SaveAsync(SaveLmsTrainingProcessRequestDto request,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | SaveAsync | VId: {VId}", request?.VId);

            if (request is null)
                return ServiceResultInfo<LmsTrainingProcessResponseDto>.ErrorResult("Training process details are required.");

            if (request.VId < 0)
                return ServiceResultInfo<LmsTrainingProcessResponseDto>.ErrorResult("Process ID cannot be negative.");

            if (string.IsNullOrWhiteSpace(request.Training))
                return ServiceResultInfo<LmsTrainingProcessResponseDto>.ErrorResult("Training Process Name is required.");

            var training = request.Training.Trim();

            if (training.Length > 100)
                return ServiceResultInfo<LmsTrainingProcessResponseDto>.ErrorResult("Training Process Name cannot exceed 100 characters.");

            var isAdd = request.VId == 0;

            logger.LogInformation("STEP:[2] | SaveAsync | Mode: {Mode}, VId: {VId}", isAdd ? "Add" : "Update", request.VId);

            var process = isAdd
                ? await processRepository.AddAsync(training, cancellationToken)
                : await processRepository.UpdateAsync(request.VId, training, cancellationToken);

            if (process is null)
                return ServiceResultInfo<LmsTrainingProcessResponseDto>.ErrorResult("Active training process not found.", HttpStatusCode.NotFound);

            logger.LogInformation("STEP:[3] | SaveAsync | Completed. VId: {VId}, Mode: {Mode}", process.VId, isAdd ? "Add" : "Update");

            return ServiceResultInfo<LmsTrainingProcessResponseDto>.SuccessResult(
                isAdd ? "Training process created successfully." : "Training process updated successfully.",
                process, isAdd ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<bool>> DeleteAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | VId: {VId}", vId);

            if (vId <= 0)
                return ServiceResultInfo<bool>.ErrorResult("A valid process ID is required.");

            var deleted = await processRepository.DeleteAsync(vId, cancellationToken);

            if (!deleted)
                return ServiceResultInfo<bool>.ErrorResult("Training process not found.", HttpStatusCode.NotFound);

            logger.LogInformation("STEP:[2] | DeleteAsync | Completed. VId: {VId}", vId);
            return ServiceResultInfo<bool>.SuccessResult("Training process deleted successfully.", true);
        }
    }
}
