using Connect.API.Extensions;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class ClientsController(IClientService clientService, ILogger<ClientsController> logger) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> UpsertAsync([FromBody] ClientDemographicsRequestDto request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | UpsertAsync | Request received. ClientId: {ClientId}", request?.ClientId);

            var result = await clientService.UpsertAsync(request, cancellationToken);

            return result.ToActionResult();
        }

        [HttpGet("{clientId:int}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int clientId, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | Request received. ClientId: {ClientId}", clientId);

            var result = await clientService.GetByIdAsync(clientId, cancellationToken);

            return result.ToActionResult();
        }
    }
}
