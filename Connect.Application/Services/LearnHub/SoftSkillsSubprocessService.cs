using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Connect.Application.Services.LearnHub
{
    public class SoftSkillsSubprocessService : ISoftSkillsSubprocessService
    {
        private readonly ISoftSkillsSubprocessRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SoftSkillsSubprocessService> _logger;

        public SoftSkillsSubprocessService(
            ISoftSkillsSubprocessRepository repository,
            ILogger<SoftSkillsSubprocessService> logger,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ServiceResultInfo<List<SoftSkillsSubprocessResponseDto>>> GetSubprocessesAsync(
            CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => _repository.GetSubprocessesAsync(ct),

                resultHandler: data =>
                    ServiceResultInfo<List<SoftSkillsSubprocessResponseDto>>
                        .SuccessResult(
                            "Subprocesses retrieved successfully.",
                            data,
                            HttpStatusCode.OK),

                logger: _logger,
                operationName: nameof(GetSubprocessesAsync),
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<List<SoftSkillsModuleResponseDto>>> GetModulesByProcessAsync(
            int processId,
            CancellationToken cancellationToken = default)
        {
            if (processId <= 0)
            {
                return ServiceResultInfo<List<SoftSkillsModuleResponseDto>>
                    .ErrorResult(
                        "Invalid Process ID.",
                        HttpStatusCode.BadRequest);
            }

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => _repository.GetModulesByProcessAsync(
                    processId, ct),

                resultHandler: data =>
                    ServiceResultInfo<List<SoftSkillsModuleResponseDto>>
                        .SuccessResult(
                            "Modules retrieved successfully.",
                            data,
                            HttpStatusCode.OK),

                logger: _logger,
                operationName: nameof(GetModulesByProcessAsync),
                logContext: new { ProcessId = processId },
                cancellationToken: cancellationToken);
        }


        public async Task<ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>> SaveSubprocessAsync(
            SoftSkillsSubprocessRequestDto request,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(SaveSubprocessAsync);

            // STEP 1: Validate request.
            if (request is null)
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                    "Subprocess details are required.", HttpStatusCode.BadRequest);

            if (request.VId < 0 || request.ProcessId <= 0 || request.ModuleId < 0)
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                    "Invalid Process, Module, or Subprocess ID.", HttpStatusCode.BadRequest);

            var training = request.Training?.Trim();
            var videoId = request.VideoId?.Trim();

            if (string.IsNullOrWhiteSpace(training))
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                    "Subprocess name is required.", HttpStatusCode.BadRequest);

            if (training.Length > 200)
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                    "Subprocess name cannot exceed 200 characters.", HttpStatusCode.BadRequest);

            if (request.IsVideo && string.IsNullOrWhiteSpace(videoId))
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                    "Video ID is required when Is Video is selected.", HttpStatusCode.BadRequest);

            if (request.IsVideo && videoId!.Length > 200)
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                    "Video ID cannot exceed 200 characters.", HttpStatusCode.BadRequest);

            bool isCreated = request.VId == 0;

            int? moduleId = request.ModuleId > 0
                ? request.ModuleId
                : null;

            int expectedParentId = moduleId ?? request.ProcessId;

            _logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed. VId: {VId}, ProcessId: {ProcessId}, ModuleId: {ModuleId}, IsCreated: {IsCreated}",
                operationName, request.VId, request.ProcessId, moduleId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<SoftSkillsSubprocessSaveResponseDto>(
                dbCall: async ct =>
                {
                    // STEP 2: Verify the existing subprocess on update.
                    if (!isCreated)
                    {
                        var existingSubprocess = await _repository.GetTrackedSubprocessByIdAsync(
                            request.VId, ct);

                        if (existingSubprocess is null)
                        {
                            _logger.LogWarning(
                                "STEP:[2] | {Operation} | Subprocess not found. VId: {VId}",
                                operationName, request.VId);

                            return new SoftSkillsSubprocessSaveResponseDto
                            {
                                VId = request.VId,
                                IsCreated = false,
                                ResultCode = -2
                            };
                        }

                        if (existingSubprocess.ProcessTraining != request.ProcessId ||
                            existingSubprocess.ParentId != expectedParentId)
                        {
                            _logger.LogWarning(
                                "STEP:[2] | {Operation} | Subprocess hierarchy mismatch. VId: {VId}, ProcessId: {ProcessId}, ModuleId: {ModuleId}",
                                operationName, request.VId, request.ProcessId, moduleId);

                            return new SoftSkillsSubprocessSaveResponseDto
                            {
                                VId = request.VId,
                                IsCreated = false,
                                ResultCode = -3
                            };
                        }
                    }

                    // STEP 3: Check duplicates under the same parent.
                    bool isDuplicate = await _repository.IsDuplicateSubprocessAsync(
                        request.ProcessId,
                        moduleId,
                        training,
                        request.VId,
                        ct);

                    if (isDuplicate)
                    {
                        _logger.LogWarning(
                            "STEP:[3] | {Operation} | Duplicate subprocess detected. VId: {VId}, ProcessId: {ProcessId}, ModuleId: {ModuleId}",
                            operationName, request.VId, request.ProcessId, moduleId);

                        return new SoftSkillsSubprocessSaveResponseDto
                        {
                            VId = request.VId,
                            IsCreated = isCreated,
                            ResultCode = -1
                        };
                    }

                    // STEP 4: Save through the existing Dapper SP.
                    var saved = await _repository.SaveSubprocessAsync(
                        request.VId,
                        request.ProcessId,
                        moduleId,
                        training,
                        request.IsVideo,
                        request.IsVideo ? videoId : null,
                        ct);

                    _logger.LogInformation(
                        "STEP:[4] | {Operation} | Save SP executed. VId: {VId}, ResultCode: {ResultCode}",
                        operationName, saved.VId, saved.ResultCode);

                    return new SoftSkillsSubprocessSaveResponseDto
                    {
                        VId = saved.VId,
                        IsCreated = isCreated,
                        ResultCode = saved.ResultCode
                    };
                },
                resultHandler: data =>
                {
                    if (data.ResultCode == -1)
                        return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                            "A subprocess with the same name already exists under this module.",
                            HttpStatusCode.Conflict);

                    if (data.ResultCode == -2)
                        return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                            "Subprocess not found.",
                            HttpStatusCode.NotFound);

                    if (data.ResultCode == -3)
                        return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                            "The subprocess does not belong to the selected process or module.",
                            HttpStatusCode.BadRequest);

                    if (data.ResultCode != 1 || data.VId <= 0)
                        return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.ErrorResult(
                            "Unable to save subprocess. Verify the process, module, and subprocess details.",
                            HttpStatusCode.BadRequest);

                    _logger.LogInformation(
                        "STEP:[5] | {Operation} | Subprocess saved successfully. VId: {VId}, IsCreated: {IsCreated}",
                        operationName, data.VId, data.IsCreated);

                    return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>.SuccessResult(
                        isCreated
                            ? "Subprocess created successfully."
                            : "Subprocess updated successfully.",
                        data,
                        isCreated
                            ? HttpStatusCode.Created
                            : HttpStatusCode.OK);
                },
                logger: _logger,
                operationName: operationName,
                logContext: new
                {
                    request.VId,
                    request.ProcessId,
                    ModuleId = moduleId,
                    IsCreated = isCreated
                },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<SoftSkillsSubprocessDeleteResponseDto>>
            DeleteSubprocessAsync(
                int vId,
                CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteSubprocessAsync);

            // STEP 1: Validate SubProcess ID
            if (vId <= 0)
            {
                return ServiceResultInfo<SoftSkillsSubprocessDeleteResponseDto>
                    .ErrorResult(
                        "Invalid SubProcess ID.",
                        HttpStatusCode.BadRequest);
            }

            // STEP 2: Execute database operation
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                SoftSkillsSubprocessDeleteResponseDto>(
                dbCall: async ct =>
                {
                    var subprocess =
                        await _repository.GetTrackedSubprocessByIdAsync(
                            vId,
                            ct);

                    if (subprocess is null)
                    {
                        _logger.LogWarning(
                            "STEP:[1] | {Operation} | SubProcess not found. VId: {VId}",
                            operationName,
                            vId);

                        return new SoftSkillsSubprocessDeleteResponseDto
                        {
                            VId = vId,
                            IsDeleted = false,
                            SubprocessExists = false
                        };
                    }

                    if (subprocess.Active == 0)
                    {
                        _logger.LogWarning(
                            "STEP:[2] | {Operation} | SubProcess already inactive. VId: {VId}",
                            operationName,
                            vId);

                        return new SoftSkillsSubprocessDeleteResponseDto
                        {
                            VId = vId,
                            IsDeleted = false,
                            SubprocessExists = true
                        };
                    }

                    // STEP 3: Soft delete
                    subprocess.Active = 0;

                    int affectedRows =
                        await _unitOfWork.SaveChangesAsync(ct);

                    _logger.LogInformation(
                        "STEP:[3] | {Operation} | SubProcess deactivated. VId: {VId}, AffectedRows: {AffectedRows}",
                        operationName,
                        vId,
                        affectedRows);

                    return new SoftSkillsSubprocessDeleteResponseDto
                    {
                        VId = vId,
                        IsDeleted = affectedRows > 0,
                        SubprocessExists = true
                    };
                },

                // STEP 4: Convert result to API response
                resultHandler: data =>
                {
                    if (!data.SubprocessExists)
                    {
                        return ServiceResultInfo<SoftSkillsSubprocessDeleteResponseDto>
                            .ErrorResult(
                                "SubProcess not found.",
                                HttpStatusCode.NotFound);
                    }

                    if (!data.IsDeleted)
                    {
                        return ServiceResultInfo<SoftSkillsSubprocessDeleteResponseDto>
                            .ErrorResult(
                                "SubProcess is already inactive or could not be updated.",
                                HttpStatusCode.Conflict);
                    }

                    return ServiceResultInfo<SoftSkillsSubprocessDeleteResponseDto>
                        .SuccessResult(
                            "SubProcess deleted successfully.",
                            data,
                            HttpStatusCode.OK);
                },

                logger: _logger,
                operationName: operationName,
                logContext: new { VId = vId },
                cancellationToken: cancellationToken);
        }

    }
}
