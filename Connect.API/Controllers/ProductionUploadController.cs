using Connect.API.Extensions;
using Connect.API.Models;
using Connect.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Connect.API.Controllers
{
    [Route("api/production-uploads")]
    [ApiController]
    public class ProductionUploadController(
    IProductionUploadService uploadService,
    ILogger<ProductionUploadController> logger) : ControllerBase
    {
        [HttpPost]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(12 * 1024 * 1024)]
        [RequestFormLimits(MultipartBodyLengthLimit = 12 * 1024 * 1024)]
        public async Task<IActionResult> Upload(
            [FromForm] ProductionUploadForm request,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "STEP:[1] | Production Upload | Request received. ClientId: {ClientId}",
                request.ClientId);

            if (request.File == null || request.File.Length == 0)
            {
                logger.LogWarning(
                    "STEP:[2] | Production Upload | No Excel file supplied.");

                return BadRequest("Please select an Excel file.");
            }

            logger.LogInformation(
                "STEP:[2] | Production Upload | File received. FileName: {FileName}, Size: {FileSize}",
                Path.GetFileName(request.File.FileName),
                request.File.Length);

            await using var stream = request.File.OpenReadStream();

            var result = await uploadService.UploadAsync(
                stream,
                request.File.FileName,
                request.File.Length,
                request.ClientId,
                request.CreatedBy,
                cancellationToken);

            logger.LogInformation(
                "STEP:[3] | Production Upload | Request completed. Success: {Success}",
                result.Success);

            return result.ToActionResult();
        }
    }
}
