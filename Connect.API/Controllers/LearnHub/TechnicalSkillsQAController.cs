using Connect.API.Extensions;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace Connect.API.Controllers.LearnHub
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "500,507")]
    [Tags("TechnicalSkillsQA")]
    public class TechnicalSkillsQAController(
        ITechnicalSkillsQAService qaService,
        ITechnicalSkillsQAExcelService excelService,
        ILogger<TechnicalSkillsQAController> logger) : ControllerBase
    {
        private int ActorUserId =>
            int.TryParse(User.FindFirstValue(JwtRegisteredClaimNames.Sub),
                out var id) ? id : 0;

        private string TraceId =>
            Activity.Current?.TraceId.ToString() ?? HttpContext.TraceIdentifier;

        private const string TemplateFileName = "TechnicalSkillsQA.xlsx";

        private const string ExcelContentType =
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        // 1. Retrieve eligible Technical Skills courses across all processes.
        [HttpGet("courses")]
        public async Task<IActionResult> GetCoursesAsync(
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            logger.LogInformation(
                "STEP:[1] | GetCoursesAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId}",
                ActorUserId, TraceId);

            var result = await qaService.GetCoursesAsync(
                ActorUserId, cancellationToken);

            logger.LogInformation(
                "STEP:[6] | GetCoursesAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Status: {Status}",
                ActorUserId, TraceId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        // 2. Download the sample Excel template for Q&A upload.
        [HttpGet("template")]
        public async Task<IActionResult> DownloadTemplateAsync(
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            logger.LogInformation(
                "STEP:[1] | DownloadTemplateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId}",
                ActorUserId, TraceId);

            var fileContent = await excelService.DownloadTemplateAsync(
                ActorUserId, cancellationToken);

            logger.LogInformation(
                "STEP:[6] | DownloadTemplateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | FileSize: {FileSize}",
                ActorUserId, TraceId, fileContent.Length);

            return File(fileContent, ExcelContentType, TemplateFileName);
        }

        // 3. Upload Excel questions and answers for a selected course.
        [HttpPost("courses/{courseVId:int}/upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadAsync(
            [FromRoute] int courseVId,
            [FromForm] TechnicalSkillsQAUploadRequestDto request,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            logger.LogInformation(
                "STEP:[1] | UploadAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | ReplaceExisting: {ReplaceExisting}",
                ActorUserId, TraceId, courseVId, request.ReplaceExisting);

            var result = await excelService.UploadAsync(
                courseVId, request, ActorUserId, cancellationToken);

            logger.LogInformation(
                "STEP:[6] | UploadAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | Status: {Status}",
                ActorUserId, TraceId, courseVId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        // 4. Retrieve questions and answers for a selected course.
        [HttpGet("courses/{courseVId:int}/questions")]
        public async Task<IActionResult> GetQuestionsAsync(
            [FromRoute] int courseVId,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            logger.LogInformation(
                "STEP:[1] | GetQuestionsAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId}",
                ActorUserId, TraceId, courseVId);

            var result = await qaService.GetQuestionsAsync(
                courseVId, ActorUserId, cancellationToken);

            logger.LogInformation(
                "STEP:[6] | GetQuestionsAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | Status: {Status}",
                ActorUserId, TraceId, courseVId, (int)result.StatusCode);

            return result.ToActionResult();
        }

        // 5. Update an individual question and its correct answer.
        [HttpPut("courses/{courseVId:int}/questions/{questionId:int}")]
        public async Task<IActionResult> UpdateAsync(
            [FromRoute] int courseVId,
            [FromRoute] int questionId,
            [FromBody] TechnicalSkillsQAUpdateRequestDto request,
            CancellationToken cancellationToken)
        {
            if (ActorUserId <= 0)
                return Unauthorized();

            logger.LogInformation(
                "STEP:[1] | UpdateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | QuestionId: {QuestionId}",
                ActorUserId, TraceId, courseVId, questionId);

            var result = await qaService.UpdateAsync(
                courseVId, questionId, request, ActorUserId, cancellationToken);

            logger.LogInformation(
                "STEP:[6] | UpdateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | QuestionId: {QuestionId} | Status: {Status}",
                ActorUserId, TraceId, courseVId, questionId,
                (int)result.StatusCode);

            return result.ToActionResult();
        }
    }
}