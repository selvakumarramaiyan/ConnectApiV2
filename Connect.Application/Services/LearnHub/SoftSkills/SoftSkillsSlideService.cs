using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub.SoftSkills
{
    public class SoftSkillsSlideService : ISoftSkillsSlideService
    {
        private readonly ILogger<SoftSkillsSlideService> _logger;

        public SoftSkillsSlideService(ILogger<SoftSkillsSlideService> logger)
        {
            _logger = logger;
        }

        public async Task<ServiceResultInfo<List<SoftSkillsSlideResponseDto>>> GetEmailEtiquetteSlidesAsync(CancellationToken cancellationToken = default)
        {
            const string operationName =
                nameof(GetEmailEtiquetteSlidesAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                List<SoftSkillsSlideResponseDto>>(
                dbCall: ct =>
                {
                    ct.ThrowIfCancellationRequested();

                    var slides = Enumerable.Range(1, 16)
                        .Select(number => new SoftSkillsSlideResponseDto
                        {
                            SlideNumber = number,
                            ImageUrl =
                                $"/learn-hub/soft-skills/email-etiquette/Slide{number}.JPG"
                        })
                        .ToList();

                    _logger.LogInformation(
                        "STEP:[2] | {Operation} | TotalSlides: {TotalSlides}",
                        operationName,
                        slides.Count);

                    return Task.FromResult(slides);
                },

                resultHandler: data =>
                    ServiceResultInfo<List<SoftSkillsSlideResponseDto>>
                        .SuccessResult(
                            "Email Etiquette slides retrieved successfully.",
                            data,
                            HttpStatusCode.OK),

                logger: _logger,
                operationName: operationName,
                logContext: new
                {
                    Module = "SoftSkills",
                    Training = "EmailEtiquette"
                },
                cancellationToken: cancellationToken);
        }


        public async Task<ServiceResultInfo<List<SoftSkillsSlideResponseDto>>> GetUsaIntroductionSlidesAsync(CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetUsaIntroductionSlidesAsync);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                List<SoftSkillsSlideResponseDto>>(
                dbCall: ct =>
                {
                    ct.ThrowIfCancellationRequested();

                    var slides = Enumerable.Range(1, 19)
                        .Select(number => new SoftSkillsSlideResponseDto
                        {
                            SlideNumber = number,
                            ImageUrl =
                                $"/learn-hub/soft-skills/usa-introduction/Slide%20{number}.JPG"
                        })
                        .ToList();

                    _logger.LogInformation(
                        "STEP:[2] | {Operation} | TotalSlides: {TotalSlides}",
                        operationName,
                        slides.Count);

                    return Task.FromResult(slides);
                },

                resultHandler: data =>
                    ServiceResultInfo<List<SoftSkillsSlideResponseDto>>
                        .SuccessResult(
                            "USA Introduction slides retrieved successfully.",
                            data,
                            HttpStatusCode.OK),

                logger: _logger,
                operationName: operationName,
                logContext: new
                {
                    Module = "SoftSkills",
                    Training = "USAIntroduction"
                },
                cancellationToken: cancellationToken);
        }

    }
}
