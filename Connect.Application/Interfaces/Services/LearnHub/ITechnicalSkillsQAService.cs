using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Connect.Application.Interfaces.Services.LearnHub;

public interface ITechnicalSkillsQAService
{
    // Retrieve eligible Technical Skills courses across all processes.
    Task<ServiceResultInfo<IEnumerable<TechnicalSkillsQACourseResponseDto>>>
        GetCoursesAsync(
            int actorUserId,
            CancellationToken cancellationToken);

    // Retrieve questions and answers for a selected course.
    Task<ServiceResultInfo<IEnumerable<TechnicalSkillsQAResponseDto>>>
        GetQuestionsAsync(
            int courseVId,
            int actorUserId,
            CancellationToken cancellationToken);

    // Validate and import Excel questions and answers.
    Task<ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>>
        ImportAsync(
            int courseVId,
            IReadOnlyList<TechnicalSkillsQAImportRowDto> rows,
            bool replaceExisting,
            int actorUserId,
            CancellationToken cancellationToken);

    // Update an individual question and its correct answer.
    Task<ServiceResultInfo<bool>> UpdateAsync(
        int courseVId,
        int questionId,
        TechnicalSkillsQAUpdateRequestDto request,
        int actorUserId,
        CancellationToken cancellationToken);
}