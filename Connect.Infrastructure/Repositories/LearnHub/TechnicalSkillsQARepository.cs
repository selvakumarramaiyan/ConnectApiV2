using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Connect.Infrastructure.Repositories.LearnHub;

public sealed class TechnicalSkillsQARepository(
    DapperContext dapperContext,
    ILogger<TechnicalSkillsQARepository> logger) : ITechnicalSkillsQARepository
{
    // Retrieve active video courses across all processes.
    public async Task<IEnumerable<TechnicalSkillsQACourseResponseDto>> GetCoursesAsync(
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | GetCoursesAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId}",
            actorUserId, traceId);

        var courses = await dapperContext
            .ExecuteStoredProcedureAsync<TechnicalSkillsQACourseResponseDto>(
                StoredProcedureNames.TechnicalSkillsQA.sp_GetTechnicalSkillsQACourses_Dig,
                null,
                cancellationToken);

        logger.LogInformation(
            "STEP:[4] | GetCoursesAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Total: {Total}",
            actorUserId, traceId, courses.Count());

        return courses;
    }

    // Retrieve questions and answers for a selected course.
    public async Task<IEnumerable<TechnicalSkillsQAResponseDto>> GetQuestionsAsync(
        int courseVId,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | GetQuestionsAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId}",
            actorUserId, traceId, courseVId);

        var parameters = new DynamicParameters();
        parameters.Add("@CourseVId", courseVId, DbType.Int32);

        var questions = await dapperContext
            .ExecuteStoredProcedureAsync<TechnicalSkillsQAResponseDto>(
                StoredProcedureNames.TechnicalSkillsQA.sp_GetTechnicalSkillsQA_Dig,
                parameters,
                cancellationToken);

        logger.LogInformation(
            "STEP:[4] | GetQuestionsAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | Total: {Total}",
            actorUserId, traceId, courseVId, questions.Count());

        return questions;
    }

    // Bulk import validated Excel questions and answers.
    public async Task<int> ImportAsync(
        int courseVId,
        IReadOnlyList<TechnicalSkillsQAImportRowDto> rows,
        bool replaceExisting,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | ImportAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | RowCount: {RowCount} | ReplaceExisting: {ReplaceExisting}",
            actorUserId, traceId, courseVId, rows.Count, replaceExisting);

        cancellationToken.ThrowIfCancellationRequested();

        // Serialize all validated rows for a single bulk database call.
        var rowsJson = JsonSerializer.Serialize(rows);

        var parameters = new DynamicParameters();
        parameters.Add("@CourseVId", courseVId, DbType.Int32);
        parameters.Add("@Rows", rowsJson, DbType.String, size: -1);
        parameters.Add("@ReplaceExisting", replaceExisting, DbType.Boolean);

        var result = await dapperContext.ExecuteStoredProcedureSingleAsync<int?>(
            StoredProcedureNames.TechnicalSkillsQA.sp_ImportTechnicalSkillsQA_Dig,
            parameters,
            cancellationToken);

        if (!result.HasValue)
            throw new InvalidOperationException(
                "The Technical Skills Q&A import procedure returned no result.");

        logger.LogInformation(
            "STEP:[4] | ImportAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | Result: {Result}",
            actorUserId, traceId, courseVId, result.Value);

        return result.Value;
    }

    // Update an individual question and its correct answer.
    public async Task<int> UpdateAsync(
        int courseVId,
        int questionId,
        TechnicalSkillsQAUpdateRequestDto request,
        int actorUserId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();

        logger.LogInformation(
            "STEP:[3] | UpdateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | QuestionId: {QuestionId}",
            actorUserId, traceId, courseVId, questionId);

        var parameters = new DynamicParameters();
        parameters.Add("@CourseVId", courseVId, DbType.Int32);
        parameters.Add("@QuestionId", questionId, DbType.Int32);
        parameters.Add("@Question", request.Question, DbType.String, size: -1);
        parameters.Add("@TypeId", request.TypeId, DbType.Int32);
        parameters.Add("@Option1", request.Option1, DbType.String, size: -1);
        parameters.Add("@Option2", request.Option2, DbType.String, size: -1);
        parameters.Add("@Option3", request.Option3, DbType.String, size: -1);
        parameters.Add("@Option4", request.Option4, DbType.String, size: -1);

        // Convert the selected correct option into four answer indicators.
        parameters.Add("@Ans1", request.CorrectOption == 1 ? 1 : 0, DbType.Int32);
        parameters.Add("@Ans2", request.CorrectOption == 2 ? 1 : 0, DbType.Int32);
        parameters.Add("@Ans3", request.CorrectOption == 3 ? 1 : 0, DbType.Int32);
        parameters.Add("@Ans4", request.CorrectOption == 4 ? 1 : 0, DbType.Int32);

        var result = await dapperContext.ExecuteStoredProcedureSingleAsync<int?>(
            StoredProcedureNames.TechnicalSkillsQA.sp_UpdateTechnicalSkillsQA_Dig,
            parameters,
            cancellationToken);

        if (!result.HasValue)
            throw new InvalidOperationException(
                "The Technical Skills Q&A update procedure returned no result.");

        logger.LogInformation(
            "STEP:[4] | UpdateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | CourseVId: {CourseVId} | QuestionId: {QuestionId} | Result: {Result}",
            actorUserId, traceId, courseVId, questionId, result.Value);

        return result.Value;
    }
}