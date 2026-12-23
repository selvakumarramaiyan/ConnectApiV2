using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Connect.Infrastructure.Repositories.LearnHub;

public sealed class TechnicalSkillsCourseRepository(
    ConnectDBContext context,
    DapperContext dapperContext,
    ILogger<TechnicalSkillsCourseRepository> logger) : ITechnicalSkillsCourseRepository
{
    private const int SuperAdmin = 500;
    private const int LmsAdmin = 507;
    private const int AccessDeniedError = 51300;
    private const string AccessDenied = "Course management access required.";

    private IQueryable<TechnicalSkillsMenuListMaster> Courses(int vId) =>
        context.TechnicalSkillsMenuListMasters.Where(c => c.VId == vId &&
            c.Path != null && c.VFlag == 1 && c.OrderId != null && c.OrderId != 0 && c.Active != null);

    public async Task<TechnicalSkillsCourseDetailsResponseDto?> GetByIdAsync(
        int vId, int actorUserId, int roleId, CancellationToken cancellationToken)
    {
        BeginOperation(nameof(GetByIdAsync), actorUserId, roleId, vId);
        var menus = context.TechnicalSkillsMenuListMasters.AsNoTracking();
        var submodules = menus.Where(s => s.ModuleId != null && s.ModuleId != 0 &&
            s.OrderId == 0 && s.Path == null);

        // Match the course grid for process-only, module-only and nested videos.
        var query =
            from c in Courses(vId).AsNoTracking()
            join process in menus on c.ProcessTraining equals (int?)process.VId into processes
            from p in processes.DefaultIfEmpty()
            join sub in submodules on c.ParentId equals (int?)sub.VId into subs
            from s in subs.DefaultIfEmpty()
            let grandId = c.GrandParentId == 0 ? (int?)null : c.GrandParentId
            let parentId = c.ParentId == 0 ? (int?)null : c.ParentId
            let moduleId = c.ParentId != null && c.ParentId == c.ProcessTraining
                ? (int?)null
                : s != null
                    ? ((s.ParentId == 0 ? (int?)null : s.ParentId) ?? grandId)
                    : (grandId ?? parentId)
            join module in menus on moduleId equals (int?)module.VId into modules
            from m in modules.DefaultIfEmpty()
            select new TechnicalSkillsCourseDetailsResponseDto
            {
                VId = c.VId,
                Training = c.Training ?? string.Empty,
                ProcessId = c.ProcessTraining,
                ProcessName = p == null ? string.Empty : p.Training ?? string.Empty,
                ModuleVId = moduleId,
                ModuleName = m == null ? string.Empty : m.Training ?? string.Empty,
                SubmoduleVId = s == null ? (int?)null : s.VId,
                SubmoduleName = s == null ? string.Empty : s.Training ?? string.Empty,
                VideoId = c.VideoId == null ? null : c.VideoId.TrimEnd(),
                Description = c.Description,
                OrderId = c.OrderId ?? 0,
                Active = c.Active ?? 0
            };

        var result = await query.SingleOrDefaultAsync(cancellationToken);
        EndOperation(nameof(GetByIdAsync), actorUserId, vId, result != null);
        return result;
    }

    public async Task<int> CreateAsync(TechnicalSkillsCourseRequestDto request,
        int actorUserId, int roleId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        BeginOperation(nameof(CreateAsync), actorUserId, roleId, null, request.ProcessId);
        var parameters = new DynamicParameters();
        parameters.Add("@LoggedInUserId", actorUserId, DbType.Int32);
        parameters.Add("@RoleId", roleId, DbType.Int32);
        parameters.Add("@Training", request.Training, DbType.String);
        parameters.Add("@ProcessId", request.ProcessId, DbType.Int32);
        parameters.Add("@VideoId", request.VideoId, DbType.String);
        parameters.Add("@ModuleVId", request.ModuleVId, DbType.Int32);
        parameters.Add("@SubmoduleVId", request.SubmoduleVId, DbType.Int32);
        parameters.Add("@Description", request.Description, DbType.String, size: -1);
        parameters.Add("@IsFirstVideo", request.IsFirstVideo, DbType.Boolean);
        parameters.Add("@ResultVId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        try
        {
            await dapperContext.ExecuteStoredProcedureNonQueryAsync(
                StoredProcedureNames.TechnicalSkills.sp_CreateTechnicalSkillsCourse_Dig,
                parameters, cancellationToken);
        }
        catch (SqlException ex) when (ex.Number == AccessDeniedError)
        {
            EndOperation(nameof(CreateAsync), actorUserId, null, false);
            throw new UnauthorizedAccessException(AccessDenied, ex);
        }
        catch (SqlException ex) when (ex.Number is >= 51301 and <= 51303)
        {
            EndOperation(nameof(CreateAsync), actorUserId, null, false);

            throw new System.ComponentModel.DataAnnotations.ValidationException(
                "Check the course title, video ID, hierarchy and description.", ex);
        }
        catch (SqlException ex) when (ex.Number is >= 51304 and <= 51306)
        {
            EndOperation(nameof(CreateAsync), actorUserId, null, false);

            throw new System.Collections.Generic.KeyNotFoundException(
                "Active course parent not found.", ex);
        }

        var id = parameters.Get<int?>("@ResultVId");
        EndOperation(nameof(CreateAsync), actorUserId, id, id is > 0);
        if (id is not > 0)
            throw new InvalidOperationException("The procedure did not return a valid course ID.");
        return id.Value;
    }

    public async Task<bool> DeleteAsync(int vId, int actorUserId, int roleId,
        CancellationToken cancellationToken)
    {
        BeginOperation(nameof(DeleteAsync), actorUserId, roleId, vId);
        var affected = await Courses(vId).Where(c => c.Active != 0)
            .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.Active, (int?)0), cancellationToken);
        EndOperation(nameof(DeleteAsync), actorUserId, vId, affected == 1);
        return affected == 1;
    }

    private void BeginOperation(string method, int actorUserId, int roleId, int? vId, int? processId = null)
    {
        logger.LogInformation(
            "STEP:[3] | {Method} | ActorUserId: {ActorUserId} | TraceId: {TraceId} | RoleId: {RoleId} | VId: {VId} | ProcessId: {ProcessId}",
            method, actorUserId, Activity.Current?.TraceId.ToString(), roleId, vId, processId);
        if (actorUserId <= 0 || roleId is not (SuperAdmin or LmsAdmin))
            throw new UnauthorizedAccessException(AccessDenied);
    }

    private void EndOperation(string method, int actorUserId, int? vId, bool matched) =>
        logger.LogInformation(
            "STEP:[4] | {Method} | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId} | Matched: {Matched}",
            method, actorUserId, Activity.Current?.TraceId.ToString(), vId, matched);
}
