using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Connect.API.Controllers
{
    [Route("api/roles")]
    [ApiController]
    [Authorize(Roles = "500")]
    public class RoleTypeController(IRoleTypeService roleTypeService, ILogger<RoleTypeController> logger) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> UpsertAsync([FromBody] RoleTypeRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | UpsertAsync | Request received. RoleId: {RoleId}", request.RoleId);

            var result = await roleTypeService.UpsertAsync(request, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("grid")]
        public async Task<IActionResult> GetGridAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null, [FromQuery] string? sortBy = "RoleName", [FromQuery] string? sortDirection = "asc",
            [FromQuery] bool? active = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetGridAsync | Role types grid request received. " +
                "Page: {Page}, PageSize: {PageSize}, Active: {Active}", page, pageSize, active);

            var result = await roleTypeService.GetGridAsync(page, pageSize, search,
                sortBy, sortDirection, active, cancellationToken);

            logger.LogInformation("STEP:[12] | GetGridAsync | Role types grid response received. ");

            return result.ToActionResult();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | Request received. IncludeInactive: {IncludeInactive}", includeInactive);

            var result = await roleTypeService.GetAllAsync(includeInactive, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{roleId:int}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute, Range(1, int.MaxValue)] int roleId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Request received. RoleId: {RoleId}", roleId);

            var result = await roleTypeService.GetByIdAsync(roleId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpDelete("{roleId:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute, Range(1, int.MaxValue)] int roleId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | Request received. RoleId: {RoleId}", roleId);

            var result = await roleTypeService.DeleteAsync(roleId, cancellationToken);

            return result.ToActionResult();
        }
    }
}