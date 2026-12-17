using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Connect.API.Controllers;

[ApiController]
[Route("api/analytics-by-processor")]
[Authorize(Roles = "500,503,505")]
public sealed class AnalyticsByProcessorController(IAnalyticsByProcessorService service, ILogger<AnalyticsByProcessorController> logger) : ControllerBase
{
    private int ActorUserId => int.TryParse(User.FindFirstValue("sub"), out var id) ? id : 0;
    private string RoleId => User.FindFirstValue("role") ?? string.Empty;

    [HttpGet("emp-monitor-report")]
    public async Task<IActionResult> GetProductionReportAsync(
        [FromQuery] AnalyticsByProcessorReportRequestDto request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("STEP:[1] | GetProductionReportAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId}",
            ActorUserId, HttpContext.TraceIdentifier);
        var result = await service.GetSummaryAsync(request, ActorUserId, RoleId, cancellationToken);
        logger.LogInformation("STEP:[6] | GetProductionReportAsync | ActorUserId: {ActorUserId} | Success: {Success} | TraceId: {TraceId}",
            ActorUserId, result.Success, HttpContext.TraceIdentifier);
        return result.ToActionResult();
    }

    [HttpGet("employees/{userId:int}/emp-monitor-report")]
    public async Task<IActionResult> GetEmployeeProductionReportAsync(
        [FromRoute] int userId,
        [FromQuery] AnalyticsByProcessorReportRequestDto request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("STEP:[1] | GetEmployeeProductionReportAsync | ActorUserId: {ActorUserId} | EmployeeUserId: {EmployeeUserId} | TraceId: {TraceId}",
            ActorUserId, userId, HttpContext.TraceIdentifier);
        var result = await service.GetDetailsAsync(userId, request, ActorUserId, RoleId, cancellationToken);
        logger.LogInformation("STEP:[6] | GetEmployeeProductionReportAsync | ActorUserId: {ActorUserId} | Success: {Success} | TraceId: {TraceId}",
            ActorUserId, result.Success, HttpContext.TraceIdentifier);
        return result.ToActionResult();
    }
}
