using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub
{
    public class SoftSkillsModuleService : ISoftSkillsModuleService
    {
        private readonly ISoftSkillsModuleRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SoftSkillsModuleService> _logger;

        public SoftSkillsModuleService(ISoftSkillsModuleRepository repository, IUnitOfWork unitOfWork,
            ILogger<SoftSkillsModuleService> logger)
        {
            _repository = repository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResultInfo<List<SoftSkillsModuleResponseDto>>> GetModulesAsync(
            CancellationToken cancellationToken = default)
        {
            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: ct => _repository.GetModulesAsync(ct),

                resultHandler: data =>
                    ServiceResultInfo<List<SoftSkillsModuleResponseDto>>
                        .SuccessResult(
                            "Modules retrieved successfully.",
                            data,
                            HttpStatusCode.OK),

                logger: _logger,
                operationName: nameof(GetModulesAsync),
                logContext: new { Module = "SoftSkills" },
                cancellationToken: cancellationToken);
        }

        public async Task<ServiceResultInfo<SoftSkillsModuleSaveResponseDto>> SaveModuleAsync(SoftSkillsModuleRequestDto request,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(SaveModuleAsync);

            // STEP 1: Validate request.
            if (request is null)
                return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.ErrorResult(
                    "Module details are required.", HttpStatusCode.BadRequest);

            if (request.VId < 0 || request.ProcessId <= 0)
                return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.ErrorResult(
                    "Invalid Module ID or Process ID.", HttpStatusCode.BadRequest);

            var training = request.Training?.Trim();

            if (string.IsNullOrWhiteSpace(training))
                return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.ErrorResult(
                    "Module name is required.", HttpStatusCode.BadRequest);

            if (training.Length > 200)
                return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.ErrorResult(
                    "Module name cannot exceed 200 characters.", HttpStatusCode.BadRequest);

            bool isCreated = request.VId == 0;

            _logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed. VId: {VId}, ProcessId: {ProcessId}, IsCreated: {IsCreated}",
                operationName, request.VId, request.ProcessId, isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<SoftSkillsModuleSaveResponseDto>(
                dbCall: async ct =>
                {
                    // STEP 2: Verify module during update.
                    if (!isCreated)
                    {
                        var existingModule = await _repository.GetTrackedModuleByIdAsync(
                            request.VId, ct);

                        if (existingModule is null)
                        {
                            _logger.LogWarning(
                                "STEP:[2] | {Operation} | Module not found. VId: {VId}",
                                operationName, request.VId);

                            return new SoftSkillsModuleSaveResponseDto
                            {
                                VId = -2,
                                IsCreated = false
                            };
                        }

                        if (existingModule.ProcessTraining != request.ProcessId)
                        {
                            _logger.LogWarning(
                                "STEP:[2] | {Operation} | Module process mismatch. VId: {VId}, ProcessId: {ProcessId}",
                                operationName, request.VId, request.ProcessId);

                            return new SoftSkillsModuleSaveResponseDto
                            {
                                VId = -3,
                                IsCreated = false
                            };
                        }
                    }

                    // STEP 3: Check duplicate module name within the same process.
                    bool isDuplicate = await _repository.IsDuplicateModuleAsync(
                        request.ProcessId,
                        training,
                        request.VId,
                        ct);

                    if (isDuplicate)
                    {
                        _logger.LogWarning(
                            "STEP:[3] | {Operation} | Duplicate module detected. VId: {VId}, ProcessId: {ProcessId}",
                            operationName, request.VId, request.ProcessId);

                        return new SoftSkillsModuleSaveResponseDto
                        {
                            VId = -1,
                            IsCreated = isCreated
                        };
                    }

                    // STEP 4: Save using existing stored procedure.
                    int savedVId = await _repository.SaveModuleAsync(
                        request.VId,
                        request.ProcessId,
                        training,
                        ct);

                    _logger.LogInformation(
                        "STEP:[4] | {Operation} | SP executed. SavedVId: {SavedVId}, ProcessId: {ProcessId}",
                        operationName, savedVId, request.ProcessId);

                    return new SoftSkillsModuleSaveResponseDto
                    {
                        VId = savedVId,
                        IsCreated = isCreated
                    };
                },
                resultHandler: data =>
                {
                    // Duplicate module.
                    if (data.VId == -1)
                        return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.ErrorResult(
                            "A module with the same name already exists under this process.",
                            HttpStatusCode.Conflict);

                    // Module not found.
                    if (data.VId == -2)
                        return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.ErrorResult(
                            "Module not found.",
                            HttpStatusCode.NotFound);

                    // Process mismatch.
                    if (data.VId == -3)
                        return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.ErrorResult(
                            "The module does not belong to the selected process.",
                            HttpStatusCode.BadRequest);

                    // SP did not return a valid saved ID.
                    if (data.VId <= 0)
                        return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.ErrorResult(
                            "Unable to save module. Verify the process and module details.",
                            HttpStatusCode.BadRequest);

                    _logger.LogInformation(
                        "STEP:[5] | {Operation} | Module saved successfully. VId: {VId}, IsCreated: {IsCreated}",
                        operationName, data.VId, data.IsCreated);

                    return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>.SuccessResult(
                        isCreated
                            ? "Module created successfully."
                            : "Module updated successfully.",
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
                    IsCreated = isCreated
                },
                cancellationToken: cancellationToken);
        }

       

    }
}
