using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub.SoftSkills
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

            if (request is null)
            {
                return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>
                    .ErrorResult(
                        "Module details are required.",
                        HttpStatusCode.BadRequest);
            }

            if (request.VId < 0 || request.ProcessId <= 0)
            {
                return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>
                    .ErrorResult(
                        "Invalid Module ID or Process ID.",
                        HttpStatusCode.BadRequest);
            }

            var training = request.Training?.Trim();

            if (string.IsNullOrWhiteSpace(training))
            {
                return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>
                    .ErrorResult("Module name is required.", HttpStatusCode.BadRequest);
            }

            if (training.Length > 200)
            {
                return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>
                    .ErrorResult("Module name cannot exceed 200 characters.", HttpStatusCode.BadRequest);
            }

            bool isCreated = request.VId == 0;

            _logger.LogInformation(
                "STEP:[1] | {Operation} | VId: {VId}, ProcessId: {ProcessId}, IsCreated: {IsCreated}",
                operationName,
                request.VId,
                request.ProcessId,
                isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                SoftSkillsModuleSaveResponseDto>(
                dbCall: async ct =>
                {
                    int savedVId = await _repository.SaveModuleAsync(
                        request.VId,
                        request.ProcessId,
                        training,
                        ct);

                    _logger.LogInformation(
                        "STEP:[2] | {Operation} | Saved VId: {VId}",
                        operationName,
                        savedVId);

                    return new SoftSkillsModuleSaveResponseDto
                    {
                        VId = savedVId,
                        IsCreated = isCreated
                    };
                },

                resultHandler: data =>
                {
                    if (data.VId <= 0)
                    {
                        _logger.LogWarning(
                            "STEP:[3] | {Operation} | Save failed. VId: {VId}, ProcessId: {ProcessId}",
                            operationName,
                            request.VId,
                            request.ProcessId);

                        return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>
                            .ErrorResult(
                                "Unable to save module. Verify the process and module details.",
                                HttpStatusCode.BadRequest);
                    }

                    _logger.LogInformation(
                        "STEP:[3] | {Operation} | Module saved successfully. VId: {VId}, IsCreated: {IsCreated}",
                        operationName,
                        data.VId,
                        data.IsCreated);

                    return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated
                                ? "Module created successfully."
                                : "Module updated successfully.",
                            data,
                            data.IsCreated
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



        public async Task<ServiceResultInfo<SoftSkillsModuleDeleteResponseDto>>
            DeleteModuleAsync(
                int vId,
                CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(DeleteModuleAsync);

            // STEP 1: Validate Module ID
            if (vId <= 0)
            {
                _logger.LogWarning(
                    "VALIDATION FAILED | {Operation} | Invalid VId: {VId}",
                    operationName,
                    vId);

                return ServiceResultInfo<SoftSkillsModuleDeleteResponseDto>
                    .ErrorResult(
                        "Invalid Module ID.",
                        HttpStatusCode.BadRequest);
            }

            _logger.LogInformation(
                "STEP:[1] | {Operation} | Validation completed. VId: {VId}",
                operationName,
                vId);

            // STEP 2: Retrieve and soft-delete the Module
            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                SoftSkillsModuleDeleteResponseDto>(
                dbCall: async ct =>
                {
                    var module = await _repository.GetTrackedModuleByIdAsync(
                        vId,
                        ct);

                    if (module is null)
                    {
                        _logger.LogWarning(
                            "STEP:[2] | {Operation} | Module not found. VId: {VId}",
                            operationName,
                            vId);

                        return new SoftSkillsModuleDeleteResponseDto
                        {
                            VId = vId,
                            IsDeleted = false,
                            ModuleExists = false
                        };
                    }

                    if (module.Active == 0)
                    {
                        _logger.LogWarning(
                            "STEP:[2] | {Operation} | Module already inactive. VId: {VId}",
                            operationName,
                            vId);

                        return new SoftSkillsModuleDeleteResponseDto
                        {
                            VId = vId,
                            IsDeleted = false,
                            ModuleExists = true
                        };
                    }

                    // STEP 3: Soft delete through EF Core tracking
                    module.Active = 0;

                    int affectedRows = await _unitOfWork.SaveChangesAsync(ct);

                    _logger.LogInformation(
                        "STEP:[3] | {Operation} | Module deactivated. VId: {VId}, AffectedRows: {AffectedRows}",
                        operationName,
                        vId,
                        affectedRows);

                    return new SoftSkillsModuleDeleteResponseDto
                    {
                        VId = vId,
                        IsDeleted = affectedRows > 0,
                        ModuleExists = true
                    };
                },

                // STEP 4: Prepare ServiceResultInfo response
                resultHandler: data =>
                {
                    if (!data.ModuleExists)
                    {
                        return ServiceResultInfo<SoftSkillsModuleDeleteResponseDto>
                            .ErrorResult(
                                "Module not found.",
                                HttpStatusCode.NotFound);
                    }

                    if (!data.IsDeleted)
                    {
                        return ServiceResultInfo<SoftSkillsModuleDeleteResponseDto>
                            .ErrorResult(
                                "Module is already inactive or could not be updated.",
                                HttpStatusCode.Conflict);
                    }

                    return ServiceResultInfo<SoftSkillsModuleDeleteResponseDto>
                        .SuccessResult(
                            "Module deleted successfully.",
                            data,
                            HttpStatusCode.OK);
                },

                logger: _logger,
                operationName: operationName,
                logContext: new
                {
                    VId = vId
                },
                cancellationToken: cancellationToken);
        }


    }
}
