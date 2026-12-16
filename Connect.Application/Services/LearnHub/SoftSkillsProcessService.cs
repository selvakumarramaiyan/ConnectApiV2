using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub
{
    public class SoftSkillsProcessService : ISoftSkillsProcessService
    {
        private readonly ISoftSkillsProcessRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SoftSkillsProcessService> _logger;

        public SoftSkillsProcessService(ISoftSkillsProcessRepository repository,
            IUnitOfWork unitOfWork, ILogger<SoftSkillsProcessService> logger)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ServiceResultInfo<List<SoftSkillsProcessResponseDto>>> GetProcessesAsync(CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => _repository.GetProcessesAsync(ct),

                resultHandler: data =>
                    ServiceResultInfo<List<SoftSkillsProcessResponseDto>>
                        .SuccessResult(
                            "Processes retrieved successfully.",
                            data,
                            HttpStatusCode.OK),

                logger: _logger,
                operationName: nameof(GetProcessesAsync),
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<SoftSkillsProcessResponseDto>> SaveProcessAsync(
            SoftSkillsProcessRequestDto request,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(SaveProcessAsync);

            if (request is null)
                return ServiceResultInfo<SoftSkillsProcessResponseDto>.ErrorResult(
                    "Process details are required.", HttpStatusCode.BadRequest);

            if (request.VId < 0)
                return ServiceResultInfo<SoftSkillsProcessResponseDto>.ErrorResult(
                    "Invalid Process ID.", HttpStatusCode.BadRequest);

            var training = request.Training?.Trim();

            if (string.IsNullOrWhiteSpace(training))
                return ServiceResultInfo<SoftSkillsProcessResponseDto>.ErrorResult(
                    "Process name is required.", HttpStatusCode.BadRequest);

            bool isCreated = request.VId == 0;

            _logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed. VId: {VId}, IsCreated: {IsCreated}",
                operationName, request.VId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    TdsMenuListMaster? process;

                    // STEP 2: Check existing record during update.
                    if (!isCreated)
                    {
                        process = await _repository.GetTrackedProcessByIdAsync(
                            request.VId, ct);

                        if (process is null)
                        {
                            _logger.LogWarning(
                                "STEP:[2] | {Operation} | Process not found. VId: {VId}",
                                operationName, request.VId);

                            return new SoftSkillsProcessResponseDto { VId = 0 };
                        }
                    }
                    else
                    {
                        process = null;
                    }

                    // STEP 3: Validate duplicate process name.
                    bool isDuplicate = await _repository.IsDuplicateProcessAsync(
                        training, request.VId, ct);

                    if (isDuplicate)
                    {
                        _logger.LogWarning(
                            "STEP:[3] | {Operation} | Duplicate process detected. VId: {VId}",
                            operationName, request.VId);

                        return new SoftSkillsProcessResponseDto { VId = -1 };
                    }

                    // STEP 4: Add or update process.
                    if (isCreated)
                    {
                        process = new TdsMenuListMaster
                        {
                            Training = training,
                            ProcessTraining = null,
                            ParentId = null,
                            Path = null,
                            Active = 1
                        };

                        await _repository.AddProcessAsync(process, ct);

                        _logger.LogInformation(
                            "STEP:[4] | {Operation} | New process added for tracking.",
                            operationName);
                    }
                    else
                    {
                        process!.Training = training;

                        _logger.LogInformation(
                            "STEP:[4] | {Operation} | Existing process updated. VId: {VId}",
                            operationName, process.VId);
                    }

                    // STEP 5: Save changes.
                    int affectedRows = await _unitOfWork.SaveChangesAsync(ct);

                    _logger.LogInformation(
                        "STEP:[5] | {Operation} | Save completed. VId: {VId}, AffectedRows: {AffectedRows}",
                        operationName, process!.VId, affectedRows);

                    return new SoftSkillsProcessResponseDto
                    {
                        VId = process.VId,
                        Training = process.Training ?? string.Empty,
                        Active = process.Active
                    };
                },
                resultHandler: data =>
                {
                    // Duplicate process.
                    if (data.VId == -1)
                        return ServiceResultInfo<SoftSkillsProcessResponseDto>.ErrorResult(
                            "A process with the same name already exists.",
                            HttpStatusCode.Conflict);

                    // Process not found.
                    if (data.VId == 0)
                        return ServiceResultInfo<SoftSkillsProcessResponseDto>.ErrorResult(
                            "Process not found.",
                            HttpStatusCode.NotFound);

                    return ServiceResultInfo<SoftSkillsProcessResponseDto>.SuccessResult(
                        isCreated
                            ? "Process created successfully."
                            : "Process updated successfully.",
                        data,
                        isCreated ? HttpStatusCode.Created : HttpStatusCode.OK);
                },
                logger: _logger,
                operationName: operationName,
                logContext: new
                {
                    request.VId,
                    IsCreated = isCreated
                },
                cancellationToken: cancellationToken);
        }
                
        public async Task<ServiceResultInfo<SoftSkillsDeleteResultDto>> DeleteAsync(string deleteType, int vId,CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteAsync);

            // STEP 1: Validate parameters
            if (vId <= 0)
            {
                return ServiceResultInfo<SoftSkillsDeleteResultDto>
                    .ErrorResult(
                        "Invalid record ID.",
                        HttpStatusCode.BadRequest);
            }

            var normalizedDeleteType = deleteType?.Trim().ToUpperInvariant();

            if (normalizedDeleteType is not ("PROCESS" or "MODULE" or "SUBPROCESS"))
            {
                return ServiceResultInfo<SoftSkillsDeleteResultDto>
                    .ErrorResult(
                        "Invalid DeleteType. Use PROCESS, MODULE or SUBPROCESS.",
                        HttpStatusCode.BadRequest);
            }

            _logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed. DeleteType: {DeleteType}, VId: {VId}",
                operationName,
                normalizedDeleteType,
                vId);

            // STEP 2: Execute repository operation
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    ct.ThrowIfCancellationRequested();

                    var result = await _repository.DeleteAsync(
                        normalizedDeleteType,
                        vId,
                        ct);

                    if (result?.Success == true)
                    {
                        _logger.LogInformation(
                            "STEP:[2] | {Operation} | Record deleted successfully. DeleteType: {DeleteType}, VId: {VId}",
                            operationName,
                            normalizedDeleteType,
                            vId);

                        return result;
                    }

                    _logger.LogWarning(
                        "STEP:[2] | {Operation} | Delete unsuccessful. DeleteType: {DeleteType}, VId: {VId}",
                        operationName,
                        normalizedDeleteType,
                        vId);

                    return result ?? new SoftSkillsDeleteResultDto
                    {
                        Success = false,
                        Message = "Record not found or already deleted.",
                        DeleteType = normalizedDeleteType,
                        VId = vId
                    };
                },

                // STEP 3: Prepare API response
                resultHandler: data =>
                {
                    if (!data.Success)
                    {
                        return ServiceResultInfo<SoftSkillsDeleteResultDto>
                            .ErrorResult(
                                data.Message,
                                HttpStatusCode.NotFound);
                    }

                    return ServiceResultInfo<SoftSkillsDeleteResultDto>
                        .SuccessResult(
                            data.Message,
                            data,
                            HttpStatusCode.OK);
                },

                logger: _logger,
                operationName: operationName,
                logContext: new
                {
                    DeleteType = normalizedDeleteType,
                    VId = vId
                },
                cancellationToken: cancellationToken);
        }

    }
}
