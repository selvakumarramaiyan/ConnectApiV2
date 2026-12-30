using Connect.Application.DTOs.Common;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/reports")]
    public class CAPALogReportController( ICAPALogReportService reportService, ILogger<CAPALogReportController> logger) : ControllerBase
    {
        private int ActorUserId =>int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id: 0;
        private string Username => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;
        private string RoleId =>User.FindFirstValue("role") ?? string.Empty;
        [HttpPost("capa-log")]
        public async Task<IActionResult> GetCAPALogReport( [FromBody] CAPALogReportRequestDto request,CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] CAPA Log Report requested by {Username}, UserId: {ActorUserId}, RoleId: {RoleId}",
                Username, ActorUserId, RoleId);

            if (ActorUserId <= 0)
                return Unauthorized();

            if (RoleId is not ("500" or "504" or "505"))
                return Forbid();

            request.LoggedInUserId = ActorUserId;
            request.RoleId = RoleId;

            var result = await reportService.GetCAPALogReportAsync(
                request, cancellationToken);

            if (result.StatusCode != HttpStatusCode.OK || result.Data is null)
                return StatusCode((int)result.StatusCode, result);

            return new ExcelStreamResult(result.Data);
        }
    }
}
