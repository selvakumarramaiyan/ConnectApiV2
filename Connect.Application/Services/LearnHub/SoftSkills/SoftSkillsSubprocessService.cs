using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Connect.Application.Services.LearnHub.SoftSkills
{
    public class SoftSkillsSubprocessService : ISoftSkillsSubprocessService
    {
        private readonly ISoftSkillsSubprocessRepository _repository;
        private readonly ILogger<SoftSkillsSubprocessService> _logger;

        public SoftSkillsSubprocessService(
            ISoftSkillsSubprocessRepository repository,
            ILogger<SoftSkillsSubprocessService> logger)
        {
            _repository = repository;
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



        public async Task<ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>>
            SaveSubprocessAsync(
                SoftSkillsSubprocessRequestDto request,
                CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(SaveSubprocessAsync);

            if (request is null)
            {
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                    .ErrorResult(
                        "Subprocess details are required.",
                        HttpStatusCode.BadRequest);
            }

            if (request.VId < 0 ||
                request.ProcessId <= 0 ||
                request.ModuleId < 0)
            {
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                    .ErrorResult(
                        "Invalid Process, Module, or Subprocess ID.",
                        HttpStatusCode.BadRequest);
            }

            var training = request.Training?.Trim();
            var videoId = request.VideoId?.Trim();

            if (string.IsNullOrWhiteSpace(training))
            {
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                    .ErrorResult(
                        "Subprocess name is required.",
                        HttpStatusCode.BadRequest);
            }

            if (request.IsVideo && string.IsNullOrWhiteSpace(videoId))
            {
                return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                    .ErrorResult(
                        "Video ID is required when Is Video is selected.",
                        HttpStatusCode.BadRequest);
            }

            bool isCreated = request.VId == 0;

            _logger.LogInformation(
                "STEP:[1] | {Operation} | VId: {VId}, ProcessId: {ProcessId}, ModuleId: {ModuleId}, IsCreated: {IsCreated}",
                operationName,
                request.VId,
                request.ProcessId,
                request.ModuleId,
                isCreated);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync(
                dbCall: async ct =>
                {
                    SoftSkillsSubprocessResultDto saved =
                        await _repository.SaveSubprocessAsync(
                            request.VId,
                            request.ProcessId,
                            request.ModuleId,
                            training!,
                            request.IsVideo,
                            request.IsVideo ? videoId : null,
                            ct);

                    _logger.LogInformation(
                        "STEP:[2] | {Operation} | VId: {VId}, ResultCode: {ResultCode}",
                        operationName,
                        saved.VId,
                        saved.ResultCode);

                    return new SoftSkillsSubprocessSaveResponseDto
                    {
                        VId = saved.VId,
                        IsCreated = isCreated,
                        ResultCode = saved.ResultCode
                    };
                },

                resultHandler: data =>
                {
                    if (data.ResultCode != 1 || data.VId <= 0)
                    {
                        _logger.LogWarning(
                            "STEP:[3] | {Operation} | Save failed. VId: {VId}, ResultCode: {ResultCode}",
                            operationName,
                            data.VId,
                            data.ResultCode);

                        return data.ResultCode switch
                        {
                            -1 => ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                                .ErrorResult(
                                    "Process not found.",
                                    HttpStatusCode.NotFound),

                            -2 => ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                                .ErrorResult(
                                    "Module not found for selected process.",
                                    HttpStatusCode.NotFound),

                            -3 => ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                                .ErrorResult(
                                    "Invalid subprocess details.",
                                    HttpStatusCode.BadRequest),

                            -4 => ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                                .ErrorResult(
                                    "Subprocess not found.",
                                    HttpStatusCode.NotFound),

                            _ => ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                                .ErrorResult(
                                    "Unable to save subprocess details.",
                                    HttpStatusCode.InternalServerError)
                        };
                    }

                    _logger.LogInformation(
                        "STEP:[3] | {Operation} | Subprocess saved successfully. VId: {VId}, IsCreated: {IsCreated}",
                        operationName,
                        data.VId,
                        data.IsCreated);

                    return ServiceResultInfo<SoftSkillsSubprocessSaveResponseDto>
                        .SuccessResult(
                            data.IsCreated
                                ? "Subprocess created successfully."
                                : "Subprocess updated successfully.",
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
                    request.ModuleId,
                    IsCreated = isCreated
                },
                cancellationToken: cancellationToken);
        }


    }
}
