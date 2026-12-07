using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Connect.API.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UserController(IUserService userService) : ControllerBase
    {
        private int ActorUserId => int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub), out var id) ? id : 0;

        [HttpGet("grid")]
        [Authorize(Roles = "500 , 504 , 505")]
        public async Task<IActionResult> GetGridAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null, [FromQuery] string? sortBy = "Username", [FromQuery] string? sortDirection = "asc", [FromQuery] bool? active = false, CancellationToken cancellationToken = default)
        {
            var result = await userService.GetGridAsync(page, pageSize, search, sortBy, sortDirection, active, cancellationToken);

            return result.ToActionResult();
        }

        //if not being used just remove
        [HttpGet("{userId:int}/time-spend")]
        [Authorize(Roles = "500 , 504 , 505")]
        public async Task<IActionResult> GetUserTimeSpend(int userId, CancellationToken cancellationToken)
        {
            var result = await userService.GetUserTimeSpendAsync(
                userId,
                cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost]
        [Authorize(Roles = "500")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(UserSavedDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateUser([FromForm] CreateUserRequestDto request, IFormFile? photo, CancellationToken ct)
        {
            var result = await userService.SaveUserAsync(0, request, photo, ActorUserId, ct);
            return result.ToActionResult();
        }

        [HttpPut("{userId:int}")]
        [Authorize(Roles = "500")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(UserSavedDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateUser(int userId, [FromForm] UpdateUserRequestDto request, IFormFile? photo, CancellationToken ct)
        {
            var result = await userService.SaveUserAsync(userId, request, photo, ActorUserId, ct);
            return result.ToActionResult();
        }

        [HttpDelete("{userId:int}")]
        [Authorize(Roles = "500")]
        public async Task<IActionResult> DeleteUser(int userId, CancellationToken cancellationToken)
        {
            var result = await userService.DeleteUserAsync(userId, cancellationToken);

            return result.ToActionResult();
        }

        [HttpPost("{userId:int}/clients")]
        [Authorize(Roles = "500 , 505")]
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
        [Authorize(Roles = "500 , 505")]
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
        [Authorize(Roles = "500 , 505")]
        public async Task<IActionResult> AssignProcesses([FromBody] AssignProcessRequestDto request)
        {
            var createdBy = ActorUserId;

            var result = await userService.AssignAsync(request, createdBy);

            return result.ToActionResult();
        }

        [HttpPut("process-assignments")]
        [Authorize(Roles = "500 , 505")]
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

        [HttpGet("managers")]
        [Authorize(Roles = "500 , 505")]
        public async Task<IActionResult> GetManagers(CancellationToken cancellationToken ,[FromQuery] int ClientID = 0)
        {
            var result = await userService.GetManagersAsync(ClientID ,cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{userId:int}/photo")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetUserPhoto(int userId, CancellationToken ct)
        {
            var result = await userService.GetUserPhotoAsync(userId, ct);

            if (result is null)
                return NotFound("User photo not found.");

            return Ok(new
            {
                result.First_Name,
                result.Last_Name,
                result.Title,
                result.Email,
                result.ContentType,
                Photo = Convert.ToBase64String(result.Content)
            });
        }

        [HttpGet] 
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
        {
            var result = await userService.GetAllAsync(cancellationToken);
            return result.ToActionResult();
        }
    }
}