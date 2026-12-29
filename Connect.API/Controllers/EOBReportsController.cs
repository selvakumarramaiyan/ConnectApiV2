using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [ApiController]
    [Route("api/reports/EOB")]
    public class EOBReportsController(IEOBReportService reportService, ILogger<EOBReportsController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;       
        [HttpPost("daily")]
        public async Task<IActionResult> GetEOBDailyReport([FromBody] EOBDailyReportRequestDto request, CancellationToken cancellationToken)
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
        [HttpPost("monthly")]
        public async Task<IActionResult> GetEOBMonthlyReport([FromBody] EOBMonthlyReportRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | ClientIDs: {ClientIDs}, ProcessorID: {ProcessorID}, Month: {Month}, Year: {Year}",
                nameof(GetEOBMonthlyReport),
                request.ClientIDs,
                request.ProcessorID,
                request.Month,
                request.Year);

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

            var result = await reportService.GetEOBMonthlyReportAsync(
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
                "STEP:[2] | {MethodName} | EOB Monthly Report generated successfully.",
                nameof(GetEOBMonthlyReport));

            return Ok(result);
        }
    }
}
