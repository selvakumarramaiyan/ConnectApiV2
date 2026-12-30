using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Connect.API.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class ClientProfileReportController( IClientProfileReportService reportService,ILogger<ClientProfileReportController> logger) : ControllerBase
    {
        [HttpPost("client-profile")]
        public async Task<IActionResult> GetClientProfileReport( [FromBody] ClientProfileReportRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | ClientIds: {ClientIds}",
                nameof(GetClientProfileReport),
                request.ClientIds is { Count: > 0 }
                    ? string.Join(",", request.ClientIds)
                    : "All");

            var result = await reportService.GetClientProfileReportAsync(
                request,
                cancellationToken);

            if (result.StatusCode != HttpStatusCode.OK ||
                result.Data is null)
            {
                return StatusCode((int)result.StatusCode, result);
            }

            logger.LogInformation(
                "STEP:[2] | {MethodName} | CSV streaming started.",
                nameof(GetClientProfileReport));

            return new ExcelStreamResult(result.Data);
        }
    }
}
