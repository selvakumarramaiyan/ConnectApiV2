using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Connect.Application.Interfaces.Repositories.LearnHub;

public interface ITechnicalSkillsQARepository
{
    // Retrieve active video courses across all processes.
    Task<IEnumerable<TechnicalSkillsQACourseResponseDto>> GetCoursesAsync(
        int actorUserId,
        CancellationToken cancellationToken);

    // Retrieve questions and answers for a selected course.
    Task<IEnumerable<TechnicalSkillsQAResponseDto>> GetQuestionsAsync(
        int courseVId,
        int actorUserId,
        CancellationToken cancellationToken);

    // Bulk import validated Excel questions and answers.
    Task<int> ImportAsync(
        int courseVId,
        IReadOnlyList<TechnicalSkillsQAImportRowDto> rows,
        bool replaceExisting,
        int actorUserId,
        CancellationToken cancellationToken);

    // Update an individual question and its correct answer.
    Task<int> UpdateAsync(
        int courseVId,
        int questionId,
        TechnicalSkillsQAUpdateRequestDto request,
        int actorUserId,
        CancellationToken cancellationToken);
}