using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllUsers(
            CancellationToken cancellationToken)
        {
            var result = await userService.GetAllAsync(cancellationToken);
            return result.ToActionResult();
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var result = await userService.GetByIdAsync(id, cancellationToken);
            return result.ToActionResult();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(
            [FromBody] UserSaveRequestDto request,
            CancellationToken cancellationToken)
        {
            var result = await userService.SaveAsync(request, cancellationToken);
            return result.ToActionResult();
        }

        [HttpGet("{userId:int}/time-spend")]
        public async Task<IActionResult> GetUserTimeSpend(
            int userId,
            CancellationToken cancellationToken)
        {
            var result = await userService.GetUserTimeSpendAsync(
                userId,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveUsers(
            CancellationToken cancellationToken)
        {
            var result = await userService.GetActiveUsersAsync(cancellationToken);
            return result.ToActionResult();
        }
    }
}