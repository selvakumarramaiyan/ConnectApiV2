using Connect.API.Extensions;
using Connect.API.Models;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionUploadController(IProductionUploadService uploadService, ILogger<ProductionUploadController> logger) : ControllerBase
    {
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(12 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 12 * 1024 * 1024)]
        public async Task<IActionResult> Upload([FromForm] ProductionUploadForm request, CancellationToken cancellationToken)
        {
            logger.LogInformation("STEP:[1] | Upload | Production upload API request received. " +
                "ClientId: {ClientId}", request.ClientId);

            if (request.File == null || request.File.Length == 0)
            {
                logger.LogWarning("STEP:[2] | Upload | No Excel file supplied.");

                return BadRequest("Please select an Excel file.");
            }

            logger.LogInformation("STEP:[2] | Upload | Uploaded file received. " +
                "FileName: {FileName}, Size: {FileSize}", Path.GetFileName(request.File.FileName), request.File.Length);

            await using var stream = request.File.OpenReadStream();

            var result = await uploadService.UploadAsync(stream,
                request.File.FileName, request.File.Length, request.ClientId,
                request.CreatedBy, cancellationToken);

            logger.LogInformation("STEP:[3] | Upload | Production upload API request completed. " +
                "Success: {Success}", result.Success);

            return result.ToActionResult();
        }
    }
}
