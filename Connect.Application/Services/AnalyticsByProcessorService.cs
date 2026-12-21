using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services;

public sealed class AnalyticsByProcessorService(IAnalyticsByProcessorRepository repository,
    ILogger<AnalyticsByProcessorService> logger) : IAnalyticsByProcessorService
{
    private static bool Allowed(string roleId) => roleId is "500" or "503" or "505";

    public async Task<ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorSummaryItemDto>>> GetSummaryAsync(
        AnalyticsByProcessorReportRequestDto request, int actorUserId, string roleId,
        CancellationToken cancellationToken = default)
    {
        if (actorUserId <= 0) return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorSummaryItemDto>>
            .ErrorResult("Invalid authenticated user.", HttpStatusCode.Unauthorized);
        if (!Allowed(roleId)) return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorSummaryItemDto>>
            .ErrorResult("Access denied.", HttpStatusCode.Forbidden);
        
        if (!HasRequiredReportFilter(request))
        {
            return ServiceResultInfo<
                PagedResponseDto<AnalyticsByProcessorSummaryItemDto>>
                .ErrorResult(
                    "At least one of Processor, Practice Area, or Reporting Manager is required.",
                    HttpStatusCode.BadRequest);
        }

        logger.LogInformation("STEP:[2] | GetSummaryAsync | UserId: {UserId} | RoleId: {RoleId} | Page: {Page}",
            actorUserId, roleId, request.Page);
        PagedResponseDto<AnalyticsByProcessorSummaryItemDto> result;
        try { result = await repository.GetSummaryAsync(request, actorUserId, roleId, cancellationToken); }
        catch (UnauthorizedAccessException) { return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorSummaryItemDto>>
            .ErrorResult("Access denied.", HttpStatusCode.Forbidden); }
        logger.LogInformation("STEP:[5] | GetSummaryAsync | UserId: {UserId} | TotalCount: {TotalCount}",
            actorUserId, result.TotalCount);
        return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorSummaryItemDto>>
            .SuccessResult("Employee Monitor production report retrieved successfully.", result);
    }

    public async Task<ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorDetailItemDto>>> GetDetailsAsync(
        int employeeUserId, AnalyticsByProcessorReportRequestDto request, int actorUserId, string roleId,
        CancellationToken cancellationToken = default)
    {
        if (actorUserId <= 0) return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorDetailItemDto>>
            .ErrorResult("Invalid authenticated user.", HttpStatusCode.Unauthorized);
        if (!Allowed(roleId)) return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorDetailItemDto>>
            .ErrorResult("Access denied.", HttpStatusCode.Forbidden);
        if (employeeUserId <= 0) return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorDetailItemDto>>
            .ErrorResult("Invalid employee user ID.", HttpStatusCode.BadRequest);

        if (!HasRequiredReportFilter(request))
        {
            return ServiceResultInfo<
                PagedResponseDto<AnalyticsByProcessorDetailItemDto>>
                .ErrorResult(
                    "At least one of Processor, Practice Area, or Reporting Manager is required.",
                    HttpStatusCode.BadRequest);
        }

        logger.LogInformation("STEP:[2] | GetDetailsAsync | UserId: {UserId} | EmployeeUserId: {EmployeeUserId}",
            actorUserId, employeeUserId);
        PagedResponseDto<AnalyticsByProcessorDetailItemDto> result;
        try { result = await repository.GetDetailsAsync(employeeUserId, request, actorUserId, roleId, cancellationToken); }
        catch (UnauthorizedAccessException) { return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorDetailItemDto>>
            .ErrorResult("Access denied.", HttpStatusCode.Forbidden); }
        logger.LogInformation("STEP:[5] | GetDetailsAsync | UserId: {UserId} | TotalCount: {TotalCount}",
            actorUserId, result.TotalCount);
        return ServiceResultInfo<PagedResponseDto<AnalyticsByProcessorDetailItemDto>>
            .SuccessResult("Employee Monitor daily report retrieved successfully.", result);
    }

    private static bool HasRequiredReportFilter(
    AnalyticsByProcessorReportRequestDto request)
    {
        return request.ProcessorId.HasValue
            || request.PracticeAreaId.HasValue
            || request.ReportingManagerId.HasValue;
    }
}
