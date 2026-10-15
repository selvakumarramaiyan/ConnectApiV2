using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityController(IActivityService activityService) : ControllerBase
    {
        [HttpPost("save")]
        public async Task<IActionResult> SaveActivity([FromBody] ActivitySaveRequestDto request, CancellationToken cancellationToken)
        {
            var result = await activityService.SaveAsync(request, cancellationToken);

            return result.ToActionResult();
        }
    }
}
