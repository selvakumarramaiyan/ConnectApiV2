using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class CAPALogController(ICAPALogService capaService, ILogger<ClientsController> logger) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id)? id : 0;
        private string Username => User.FindFirstValue(JwtRegisteredClaimNames.UniqueName) ?? string.Empty;
        private string RoleId =>User.FindFirstValue("role") ?? string.Empty;

        [HttpGet("grid")]      
        public async Task<IActionResult> GetCAPAGridAsync([FromQuery] int month,[FromQuery] int year,[FromQuery] int page = 1,[FromQuery] int pageSize = 10,[FromQuery] string? search = null,[FromQuery] string? sortBy = "CAPAID",[FromQuery] string? sortDirection = "desc",[FromQuery] long? capaId = null,[FromQuery] long? referenceId = null,[FromQuery] string? status = null,CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetCAPAGridAsync | Request received. UserId: {UserId}, RoleId: {RoleId}, Month: {Month}, Year: {Year}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                ActorUserId, RoleId, month, year, page, pageSize,
                search, sortBy, sortDirection);

                var result = await capaService.GetGridAsync(ActorUserId, RoleId, month,year,page,pageSize,search,sortBy,sortDirection,capaId,referenceId,status,cancellationToken);

            return result.ToActionResult();
        }
        [HttpPost]
        [Authorize(Roles = "500,505")]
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
        [Authorize(Roles = "500,505")]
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
        public async Task<IActionResult> GetCapaErrorAllAsync([FromQuery] string type = "All", [FromQuery] int? errorId = null, CancellationToken cancellationToken = default)
        {
            var result = await capaService.GetCapaErrorAllAsync(
                type,
                errorId,
                cancellationToken);

            return result.ToActionResult();
        }
        [HttpGet("CapaError/{id:int}")]
        public async Task<IActionResult> GetCapaErrorByIdAsync(int id, CancellationToken cancellationToken)
        {
            var result = await capaService.GetCapaErrorByIdAsync(id,cancellationToken);

            return result.ToActionResult();
        }
        [HttpPost("CapaError")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> UpsertAsync([FromBody] CAPAErrorMasterRequestDto request,CancellationToken cancellationToken)
        {
            var result = await capaService.CapaErrorUpsertAsync(request, ActorUserId, cancellationToken);
            return result.ToActionResult();
        }
        [HttpDelete("CapaError/{id:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> DeleteAsync(int id,CancellationToken cancellationToken)
        {
            var result = await capaService.CapaErrorDeleteAsync(id,cancellationToken);
            return result.ToActionResult();
        }
    }
}
