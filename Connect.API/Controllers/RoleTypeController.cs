using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Connect.API.Controllers
{
        [AllowAnonymous]    
        [Route("api/roles")]
        [ApiController]
        public class RoleTypeController(IRoleTypeService roleTypeService, ILogger<RoleTypeController> logger) : ControllerBase
        {
            [HttpPost]
            public async Task<IActionResult> UpsertAsync([FromBody] RoleTypeRequestDto request, CancellationToken cancellationToken)
            {
                logger.LogInformation("STEP:[1] | UpsertAsync | Request received. RoleId: {RoleId}", request.RoleId);

                var result = await roleTypeService.UpsertAsync(request, cancellationToken);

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
