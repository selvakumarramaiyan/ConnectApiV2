using Connect.API.Extensions;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers.LearnHub
{
    [ApiController]
    [Route("api/[controller]")]
    public class SoftSkillsDashboardController(ISoftSkillsDashboardService dashboardService,
        ILogger<SoftSkillsDashboardController> logger) : ControllerBase
    {
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardAsync([FromQuery] int? selectedUserId = null, CancellationToken cancellationToken = default)
        {
            var ActorUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (ActorUserId <= 0)
            {
                logger.LogWarning("GetDashboard | Missing or invalid UserId in JWT.");

                return Unauthorized(new
                {
                    Message = "Invalid user authentication."
                });
            }

            // SuperAdmin and LMSAdmin can view other employees' dashboards
            bool CanViewAllUsers = User.IsInRole("500") || User.IsInRole("507");

            logger.LogInformation("STEP:[1] | GetDashboardAsync | ActorUserId: {ActorUserId}, IsSuperAdmin: {IsSuperAdmin}, SelectedUserId: {SelectedUserId}",
                ActorUserId, CanViewAllUsers, selectedUserId);

            var result = await dashboardService.GetDashboardAsync(ActorUserId, CanViewAllUsers, selectedUserId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("grid")]
        public async Task<IActionResult> GetGridAsync([FromQuery] int? selectedUserId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null, [FromQuery] string? sortBy = "OrderId", [FromQuery] string? sortDirection = "asc",
            [FromQuery] bool? isCompleted = null, CancellationToken cancellationToken = default)
        {

            var ActorUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (ActorUserId <= 0)
            {
                logger.LogWarning("GetDashboard | Missing or invalid UserId in JWT.");

                return Unauthorized(new
                {
                    Message = "Invalid user authentication."
                });
            }

            // SuperAdmin and LMSAdmin can view other employees' dashboards
            bool CanViewAllUsers = User.IsInRole("500") || User.IsInRole("507");

            logger.LogInformation("STEP:[1] | GetGridAsync | ActorUserId: {ActorUserId}, Page: {Page}, PageSize: {PageSize}, Search: {Search}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                ActorUserId, page, pageSize, search, sortBy, sortDirection);

            var result = await dashboardService.GetGridAsync(ActorUserId, CanViewAllUsers, selectedUserId, page, pageSize, search, sortBy, sortDirection, isCompleted, cancellationToken);

            return result.ToActionResult();
        }

    }
}
