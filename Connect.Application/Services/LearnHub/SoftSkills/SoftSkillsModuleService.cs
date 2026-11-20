using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub.SoftSkills
{
    public class SoftSkillsModuleService : ISoftSkillsModuleService
    {
        private readonly ISoftSkillsModuleRepository _repository;
        private readonly ILogger<SoftSkillsModuleService> _logger;

        public SoftSkillsModuleService(ISoftSkillsModuleRepository repository,
            ILogger<SoftSkillsModuleService> logger)
        {
            _repository = repository;
            _logger = logger;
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


        public async Task<ServiceResultInfo<SoftSkillsModuleSaveResponseDto>> SaveModuleAsync(
            SoftSkillsModuleRequestDto request, CancellationToken cancellationToken = default)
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
                    .ErrorResult(
                        "Module name is required.",
                        HttpStatusCode.BadRequest);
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
                    int vId = await _repository.SaveModuleAsync(
                        request.VId,
                        request.ProcessId,
                        training,
                        ct);

                    _logger.LogInformation(
                        "STEP:[2] | {Operation} | Saved VId: {VId}",
                        operationName,
                        vId);

                    return new SoftSkillsModuleSaveResponseDto
                    {
                        VId = vId,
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
                            data.VId,
                            request.ProcessId);

                        return ServiceResultInfo<SoftSkillsModuleSaveResponseDto>
                            .ErrorResult(
                                "Process or module not found.",
                                HttpStatusCode.NotFound);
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

    }
}
