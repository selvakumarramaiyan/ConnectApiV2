using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Connect.Application.Services.LearnHub;

public sealed class TechnicalSkillsQAService(
    ITechnicalSkillsQARepository repository,
    ILogger<TechnicalSkillsQAService> logger) : ITechnicalSkillsQAService
{
    // Retrieve eligible Technical Skills courses across all processes.
    public async Task<ServiceResultInfo<IEnumerable<TechnicalSkillsQACourseResponseDto>>>
        GetCoursesAsync(
            int actorUserId,
            CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[2] | GetCoursesAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId}",
            actorUserId, traceId);

        return await ServiceExecutionHelper.ExecuteServiceCallAsync(
            dbCall: ct => repository.GetCoursesAsync(actorUserId, ct),
            resultHandler: courses =>
                ServiceResultInfo<IEnumerable<TechnicalSkillsQACourseResponseDto>>
                    .SuccessResult(
                        "Technical Skills courses retrieved successfully.",
                        courses),
            logger: logger,
            operationName: nameof(GetCoursesAsync),
            logContext: new { actorUserId, traceId },
            cancellationToken: cancellationToken);
    }

    // Retrieve questions and answers for a selected course.
    public async Task<ServiceResultInfo<IEnumerable<TechnicalSkillsQAResponseDto>>>
        GetQuestionsAsync(
            int courseVId,
            int actorUserId,
            CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[2] | GetQuestionsAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId}",
            actorUserId, traceId, courseVId);

        if (courseVId <= 0)
            return ServiceResultInfo<IEnumerable<TechnicalSkillsQAResponseDto>>
                .ErrorResult("Course ID must be a positive integer.");

        return await ServiceExecutionHelper.ExecuteServiceCallAsync(
            dbCall: ct => repository.GetQuestionsAsync(
                courseVId, actorUserId, ct),
            resultHandler: questions =>
                ServiceResultInfo<IEnumerable<TechnicalSkillsQAResponseDto>>
                    .SuccessResult(
                        questions.Any()
                            ? "Questions and answers retrieved successfully."
                            : "No questions found for the selected course.",
                        questions),
            logger: logger,
            operationName: nameof(GetQuestionsAsync),
            logContext: new { actorUserId, traceId, courseVId },
            cancellationToken: cancellationToken);
    }

    // Validate and import Excel questions and answers.
    public async Task<ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>>
        ImportAsync(
            int courseVId,
            IReadOnlyList<TechnicalSkillsQAImportRowDto> rows,
            bool replaceExisting,
            int actorUserId,
            CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[2] | ImportAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | RowCount: {RowCount} | ReplaceExisting: {ReplaceExisting}",
            actorUserId, traceId, courseVId, rows?.Count ?? 0, replaceExisting);

        if (courseVId <= 0)
            return ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>
                .ErrorResult("Course ID must be a positive integer.");

        if (rows is null || rows.Count == 0)
            return ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>
                .ErrorResult("The uploaded Excel file contains no questions.");

        // Validate every imported question before calling the repository.
        for (var index = 0; index < rows.Count; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var row = rows[index];
            var excelRowNumber = row?.ExcelRowNumber ?? (index + 2);

            if (row is null)
                return ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>
                    .ErrorResult($"Excel row {excelRowNumber}: Invalid question data.");

            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(row);

            if (!Validator.TryValidateObject(
                row, validationContext, validationResults, true))
            {
                var validationMessage = validationResults
                    .FirstOrDefault()?.ErrorMessage ?? "Invalid question data.";

                logger.LogWarning(
                    "STEP:[2] | ImportAsync | Excel validation failed | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | RowNumber: {RowNumber}",
                    actorUserId, traceId, courseVId, excelRowNumber);

                return ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>
                    .ErrorResult($"Excel row {excelRowNumber}: {validationMessage}");
            }
        }

        // Import all validated questions in a single database transaction.
        var result = await repository.ImportAsync(
            courseVId, rows, replaceExisting, actorUserId, cancellationToken);

        logger.LogInformation(
            "STEP:[5] | ImportAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | Result: {Result}",
            actorUserId, traceId, courseVId, result);

        if (result == 0)
            return ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>
                .ErrorResult(
                    "Active course not found.",
                    HttpStatusCode.NotFound);

        if (result == -1)
            return ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>
                .ErrorResult(
                    "Questions already exist for this course. Do you want to replace them?",
                    HttpStatusCode.Conflict);

        if (result is >= -8 and <= -2)
            return ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>
                .ErrorResult(GetValidationMessage(result));

        if (result < 0)
            throw new InvalidOperationException(
                "Unexpected Technical Skills Q&A import result.");

        var response = new TechnicalSkillsQAUploadResponseDto
        {
            CourseVId = courseVId,
            UploadedCount = result
        };

        return ServiceResultInfo<TechnicalSkillsQAUploadResponseDto>
            .SuccessResult(
                "Questions uploaded successfully.",
                response,
                HttpStatusCode.Created);
    }

    // Update an individual question and its correct answer.
    public async Task<ServiceResultInfo<bool>> UpdateAsync(
        int courseVId,
        int questionId,
        TechnicalSkillsQAUpdateRequestDto request,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[2] | UpdateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | QuestionId: {QuestionId}",
            actorUserId, traceId, courseVId, questionId);

        if (courseVId <= 0)
            return ServiceResultInfo<bool>
                .ErrorResult("Course ID must be a positive integer.");

        if (questionId <= 0)
            return ServiceResultInfo<bool>
                .ErrorResult("Question ID must be a positive integer.");

        var result = await repository.UpdateAsync(
            courseVId, questionId, request, actorUserId, cancellationToken);

        logger.LogInformation(
            "STEP:[5] | UpdateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | QuestionId: {QuestionId} | Result: {Result}",
            actorUserId, traceId, courseVId, questionId, result);

        if (result == 0)
            return ServiceResultInfo<bool>
                .ErrorResult(
                    "Active course or question not found.",
                    HttpStatusCode.NotFound);

        if (result is >= -8 and <= -2)
            return ServiceResultInfo<bool>
                .ErrorResult(GetValidationMessage(result));

        if (result != 1)
            throw new InvalidOperationException(
                "Unexpected Technical Skills Q&A update result.");

        return ServiceResultInfo<bool>
            .SuccessResult("Question updated successfully.", true);
    }

    // Reuse stored procedure validation messages for import and update.
    private static string GetValidationMessage(int result)
    {
        return result switch
        {
            -2 => "Invalid question data.",
            -3 => "No option chosen.",
            -4 => "Only one option can be selected.",
            -5 => "Invalid question type.",
            -6 => "The selected answer option is empty.",
            -7 => "Answer values must be either 0 or 1.",
            -8 => "Invalid Yes/No or True/False question.",
            _ => throw new ArgumentOutOfRangeException(nameof(result))
        };
    }
}