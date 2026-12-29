using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Connect.API.Controllers
{

    [ApiController]
    [Route("api/reports")]
    public class MISReportsController(IMISReportService reportService, ILogger<MISReportsController> logger) : ControllerBase
    {
        [HttpPost("mis")]
        public async Task<IActionResult> GetMISReport( [FromBody] MISReportRequestDto request,  CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | Action: {Action}, Month: {Month}, Year: {Year}",
                nameof(GetMISReport),
                request.Action,
                request.Month,
                request.Year);

            var result = await reportService.GetMISReportAsync(
                request,
                cancellationToken);

            if (result.StatusCode != HttpStatusCode.OK ||
                result.Data is null)
            {
                return StatusCode((int)result.StatusCode, result);
            }

            logger.LogInformation(
                "STEP:[2] | {MethodName} | CSV streaming started.",
                nameof(GetMISReport));

            return new CsvStreamResult(result.Data);
        }
    }

}
