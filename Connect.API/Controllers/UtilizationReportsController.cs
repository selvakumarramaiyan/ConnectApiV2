using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Connect.API.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class UtilizationReportsController(IUtilizationReportService reportService,ILogger<UtilizationReportsController> logger): ControllerBase
    {
        [HttpPost("utilization")]
        public async Task<IActionResult> GetUtilizationReport([FromBody] UtilizationReportRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | {MethodName} | FromDate: {FromDate}, ToDate: {ToDate}",
                nameof(GetUtilizationReport),
                request.FromDate,
                request.ToDate);

            var result = await reportService.GetUtilizationReportAsync(
                request,
                cancellationToken);

            if (result.StatusCode != HttpStatusCode.OK ||
                result.Data is null)
            {
                return StatusCode((int)result.StatusCode, result);
            }

            logger.LogInformation(
                "STEP:[2] | {MethodName} | CSV streaming started.",
                nameof(GetUtilizationReport));

            return new CsvStreamResult(result.Data);
        }
    }
}
