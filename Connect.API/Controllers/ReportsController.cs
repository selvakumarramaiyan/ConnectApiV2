using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Connect.Application.ReportService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class ReportsController(IReportService reportService, ILogger<RoleTypeController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;
        private string RoleId => User.FindFirstValue("role") ?? string.Empty;
        [HttpPost("consolidated")]
        public async Task<IActionResult> GetConsolidatedReport([FromBody] ConsolidatedReportRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | FromDate: {FromDate}, ToDate: {ToDate}",
                nameof(GetConsolidatedReport),
                request.FromDate,
                request.ToDate);

            var result = await reportService.GetConsolidatedReportAsync(
                request,
                ActorUserId,
                RoleId,
                cancellationToken);

            if (result.StatusCode != HttpStatusCode.OK || result.Data is null)
                return StatusCode((int)result.StatusCode, result);

            logger.LogInformation(
                "STEP:[2] | {MethodName} | CSV streaming started.",
                nameof(GetConsolidatedReport));

            return new CsvStreamResult(result.Data);
        }
        [HttpPost("eob-daily")]
        public async Task<IActionResult> GetEOBDailyReport([FromBody] EOBDailyReportRequestDto request,CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | ClientIDs: {ClientIDs}, ProcessorID: {ProcessorID}, ProcessDate: {ProcessDate}",
                nameof(GetEOBDailyReport),
                request.ClientIDs,
                request.ProcessorID,
                request.ProcessDate);

            // ---------------------------------------------------------
            // 1. USER AUTHENTICATION
            // ---------------------------------------------------------

            if (ActorUserId <= 0)
            {
                return Unauthorized(
                    "Invalid or missing logged-in user.");
            }

            // ---------------------------------------------------------
            // 2. CALL SERVICE
            // ---------------------------------------------------------

            var result = await reportService.GetEOBDailyReportAsync(
                request,
                ActorUserId,
                cancellationToken);

            // ---------------------------------------------------------
            // 3. HANDLE RESPONSE
            // ---------------------------------------------------------

            if (result.StatusCode != HttpStatusCode.OK || result.Data is null)
            {
                return StatusCode((int)result.StatusCode, result);
            }

            logger.LogInformation(
                "STEP:[2] | {MethodName} | EOB Daily Report generated successfully.",
                nameof(GetEOBDailyReport));

            return Ok(result);
        }
    }
}
