using Connect.API.Extensions;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers.LearnHub
{
    [ApiController]
    [Route("api/SoftSkills/dashboard")]
    public class SoftSkillsDashboardController(ISoftSkillsDashboardService dashboardService,
        ILogger<SoftSkillsDashboardController> logger) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetDashboard([FromQuery] int? userId, CancellationToken cancellationToken)
        {
            var actorUserId = int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

            if (actorUserId <= 0)
            {
                logger.LogWarning("GetDashboard | Missing or invalid UserId in JWT.");

                return Unauthorized(new
                {
                    Message = "Invalid user authentication."
                });
            }

            bool isSuperAdmin = User.IsInRole("500");

            logger.LogInformation(
                "STEP:[1] | GetDashboard | ActorUserId: {ActorUserId}, IsSuperAdmin: {IsSuperAdmin}, SelectedUserId: {SelectedUserId}",
                actorUserId, isSuperAdmin, userId);

            var result = await dashboardService.GetDashboardAsync(actorUserId, isSuperAdmin, userId, cancellationToken);

            return result.ToActionResult();
        }
    }
}
