using Connect.API.Extensions;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardController(IDashboardService dashboardService, ILogger<DashboardController> logger) : ControllerBase
    {
        //[Authorize(Roles = "500")]
        [HttpGet("grid")]
        public async Task<IActionResult> GetGridAsync([FromQuery] int clientId, [FromQuery] int year, [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 50, [FromQuery] string? search = null, [FromQuery] string? sortBy = "MonthId", 
            [FromQuery] string? sortDirection = "asc", [FromQuery] bool? active = false, 
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetGridAsync | Hours availability grid request received. " +
                "ClientId: {ClientId}, Year: {Year}, Page: {Page}, PageSize: {PageSize}, Active: {Active}",
                clientId, year, page, pageSize, active);

            var result = await dashboardService.GetGridAsync(clientId, year, page, pageSize, search,
                sortBy, sortDirection, active, cancellationToken);

            logger.LogInformation("STEP:[12] | GetGridAsync | Hours availability grid response received. ");

            return result.ToActionResult();
        }
    }
}
