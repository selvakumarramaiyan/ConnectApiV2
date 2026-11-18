using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class CAPALogController(ICAPALogService capaService, ILogger<ClientsController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;

        private string Username => User.FindFirstValue("UniqueName") ?? string.Empty;
        private string roleId => User.FindFirstValue(ClaimTypes.Role)?? string.Empty;
        [HttpGet("grid")]
        //[Authorize(Roles = "500,504,505")]
        public async Task<IActionResult> GetCAPAGridAsync([FromQuery] int month,[FromQuery] int year,[FromQuery] int page = 1,[FromQuery] int pageSize = 10,[FromQuery] string? search = null,[FromQuery] string? sortBy = "CAPAID",[FromQuery] string? sortDirection = "desc",[FromQuery] long? capaId = null,[FromQuery] long? referenceId = null,[FromQuery] string? status = null,CancellationToken cancellationToken = default)
        {
           

            logger.LogInformation(
                "STEP:[1] | GetCAPAGridAsync | Request received. UserId: {UserId}, RoleId: {RoleId}, Month: {Month}, Year: {Year}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                ActorUserId, roleId, month, year, page, pageSize,
                search, sortBy, sortDirection);

                var result = await capaService.GetGridAsync(
                ActorUserId,
                roleId,
                month,
                year,
                page,
                pageSize,
                search,
                sortBy,
                sortDirection,
                capaId,
                referenceId,
                status,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost]
      //  [Authorize(Roles = "500,504,505")]
        public async Task<IActionResult> UpsertAsync([FromBody] CAPALogRequestDto request,CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | UpsertAsync | Request received. CAPAID: {CAPAID}",
                request.CAPAID);

            var result = await capaService.UpsertAsync(
                request,
                ActorUserId,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{capaId:long}")]
        //[Authorize]
        public async Task<IActionResult> GetByIdAsync( [FromRoute] long capaId, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | GetByIdAsync | Request received. CAPAID: {CAPAID}",
                capaId);

            var result = await capaService.GetByIdAsync(
                capaId,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("{capaId:long}")]
        //[Authorize(Roles = "500")]
        public async Task<IActionResult> DeleteAsync( [FromRoute] long capaId, CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | DeleteAsync | Request received. CAPAID: {CAPAID}",
                capaId);

            var result = await capaService.DeleteAsync(
                capaId,
                ActorUserId, Username,
                cancellationToken);

            return result.ToActionResult();
        }

        //Capa error 
     
        [HttpGet("CapaError")]
        public async Task<IActionResult> GetCapaErrorAllAsync(
            CancellationToken cancellationToken)
        {
            var result = await capaService.GetCapaErrorAllAsync(
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("CapaError/{id:int}")]
        public async Task<IActionResult> GetCapaErrorByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await capaService.GetCapaErrorByIdAsync(
                id,
                cancellationToken);

            return result.ToActionResult();
        }
        [HttpPost("CapaError")]
        public async Task<IActionResult> UpsertAsync([FromBody] CAPAErrorMasterRequestDto request,CancellationToken cancellationToken)
        {
            var result = await capaService.CapaErrorUpsertAsync(request, ActorUserId, cancellationToken);
            return result.ToActionResult();
        }

        [HttpDelete("CapaError/{id:int}")]
        public async Task<IActionResult> DeleteAsync(int id,CancellationToken cancellationToken)
        {
            var result = await capaService.CapaErrorDeleteAsync(id,cancellationToken);
            return result.ToActionResult();
        }
    }
}
