using Connect.API.Extensions;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginHistoryController(ILoginHistoryService loginHistoryService) : ControllerBase
    {
        [HttpGet("user/{uid:int}")]
        public async Task<IActionResult> GetByUidAsync(int uid, CancellationToken cancellationToken)
        {
            var result = await loginHistoryService.GetByUidAsync(uid, cancellationToken);

            return result.ToActionResult();
        }
    }
}
