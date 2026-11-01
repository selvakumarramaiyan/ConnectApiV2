using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Services;
using Connect.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [AllowAnonymous]
    [Route("api/users")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirst("sub")?.Value, out var id) ? id : 0;

        [HttpGet]
        public async Task<IActionResult> GetAllUsers( [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortBy = "Username", [FromQuery] string? sortDirection = "asc", CancellationToken cancellationToken = default)
        {
            var result = await userService.GetAllAsync(    page,
                pageSize,
                search,
                sortBy,
                sortDirection,
                cancellationToken);

            return result.ToActionResult();
        }

        //if not being used just remove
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

        //if not being used just remove
        [HttpGet("active")]
        public async Task<IActionResult> GetActiveUsers(
            CancellationToken cancellationToken)
        {
            var result = await userService.GetActiveUsersAsync(cancellationToken);
            return result.ToActionResult();
        }




        [HttpPost]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(UserSavedDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateUser(
    [FromForm] CreateUserRequestDto request, IFormFile? photo, CancellationToken ct)
        {
            var result = await userService.CreateUserAsync(request, photo, ActorUserId, ct);
            return result.ToActionResult();
        }

        [HttpPut("{userId:int}")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(UserSavedDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUser(
            int userId, [FromForm] UpdateUserRequestDto request, IFormFile? photo, CancellationToken ct)
        {
            var result = await userService.UpdateUserAsync(userId, request, photo, ActorUserId, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{userId:int}")]
        public async Task<IActionResult> DeleteUser(int userId, CancellationToken cancellationToken)
        {
            var result = await userService.DeleteUserAsync(
                userId,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost("{userId:int}/clients")]
        public async Task<IActionResult> AssignClient(int userId, [FromBody] UserClientAssignRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorUserId = ActorUserId;

                var newCid = await userService.AssignClientAsync(
                    userId,
                    request,
                    actorUserId,
                    cancellationToken);

                return Ok(new
                {
                    message = "Client assigned successfully.",
                    userId,
                    newCID = newCid
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{userId:int}/clients")]
        public async Task<IActionResult> UpdateClient(int userId, [FromBody] UserClientUpdateRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorUserId = ActorUserId;

                var cid = await userService.UpdateClientAsync(
                    userId,
                    request,
                    actorUserId,
                    cancellationToken);

                return Ok(new
                {
                    message = "Client assignment updated successfully.",
                    userId,
                    CID = cid
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }

        [HttpPost("process-assignments")]
        public async Task<IActionResult> AssignProcesses([FromBody] AssignProcessRequestDto request)
        {
            var createdBy = ActorUserId;

            var result = await userService.AssignAsync(request, createdBy);

            return result.ToActionResult();
        }

        [HttpPut("process-assignments")]
        public async Task<IActionResult> UpdateProcesses([FromBody] UpdateProcessRequestDto request)
        {
            var updatedBy = ActorUserId;

            var result = await userService.UpdateAsync(request, updatedBy);

            return result.ToActionResult();
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var result = await userService.GetByIdAsync(id, cancellationToken);
            return result.ToActionResult();
        }
    }
}