using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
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
    public async Task<PagedResponseDto<TechnicalSkillsCourseResponseDto>> GetGridAsync(
        TechnicalSkillsCourseGridRequestDto request,
        int actorUserId,
        int roleId,
        CancellationToken cancellationToken)
    {
        var traceId = Activity.Current?.TraceId.ToString();
        logger.LogInformation(
            "STEP:[3] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | RoleId: {RoleId} | Page: {Page} | PageSize: {PageSize}",
            actorUserId, traceId, roleId, request.Page, request.PageSize);

        var parameters = new DynamicParameters();
        parameters.Add("@LoggedInUserId", actorUserId, DbType.Int32);
        parameters.Add("@RoleId", roleId, DbType.Int32);
        parameters.Add("@Page", request.Page, DbType.Int32);
        parameters.Add("@PageSize", request.PageSize, DbType.Int32);
        parameters.Add("@Search", request.Search, DbType.String);
        parameters.Add("@SortBy", request.SortBy, DbType.String);
        parameters.Add("@SortDirection", request.SortDirection, DbType.String);
        parameters.Add("@Active", request.Active, DbType.Boolean);
        parameters.Add("@CourseStatus", request.CourseStatus, DbType.Int32);
        parameters.Add("@ProcessId", request.ProcessId, DbType.Int32);
        parameters.Add("@ModuleVId", request.ModuleVId, DbType.Int32);
        parameters.Add("@SubmoduleVId", request.SubmoduleVId, DbType.Int32);

        using var grid = await dapperContext.ExecuteStoredProcedureMultipleAsync(
            StoredProcedureNames.TechnicalSkills.sp_GetTechnicalSkillsCourseGrid_Dig,
            parameters, cancellationToken);

        var page = await TechnicalSkillsTrainingGridRepository.ReadGridAsync<TechnicalSkillsCourseResponseDto>(
            grid, request.Page, request.PageSize);

        logger.LogInformation(
            "STEP:[4] | GetGridAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | Total: {Total}",
            actorUserId, traceId, page.TotalCount);
        return page;
    }

    private IQueryable<TechnicalSkillsMenuListMaster> Courses(
    int vId, bool includeNonVideo = false) =>
    context.TechnicalSkillsMenuListMasters.Where(c =>
        c.VId == vId &&
        c.Active != null &&
        (
            (c.Path != null &&
             c.VFlag == 1 &&
             c.OrderId != null &&
             c.OrderId != 0)
            ||
            (includeNonVideo &&
             c.ProcessTraining != null &&
             c.ParentId != null &&
             c.VFlag == 0 &&
             c.OrderId == 0 &&
             c.ModuleId == null &&
             c.Path == null)
        ));

    public async Task<TechnicalSkillsCourseDetailsResponseDto?> GetByIdAsync(
        int vId, int actorUserId, int roleId, CancellationToken cancellationToken, bool includeNonVideo = false)
    {
        logger.LogInformation(
            "STEP:[3] | GetByIdAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
            actorUserId, Activity.Current?.TraceId.ToString(), vId);
        var menus = context.TechnicalSkillsMenuListMasters.AsNoTracking();
        var submodules = menus.Where(s => s.ModuleId != null && s.ModuleId != 0 &&
            s.OrderId == 0 && s.Path == null);

        // Match the course grid for process-only, module-only and nested videos.
        var query =
            from c in Courses(vId, includeNonVideo).AsNoTracking()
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
                VideoId = c.VideoId == null ? null : c.VideoId!.TrimEnd(),
                Description = c.Description,
                OrderId = c.OrderId ?? 0,
                Active = c.Active ?? 0
            };

        var result = await query.SingleOrDefaultAsync(cancellationToken);
        logger.LogInformation(
            "STEP:[4] | GetByIdAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId} | Matched: {Matched}",
            actorUserId, Activity.Current?.TraceId.ToString(), vId, result != null);
        return result;
    }

    public async Task<int> CreateAsync(TechnicalSkillsCourseRequestDto request,
        int actorUserId, int roleId, CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "STEP:[3] | CreateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | ProcessId: {ProcessId}",
            actorUserId, Activity.Current?.TraceId.ToString(), request.ProcessId);

        var parameters = new DynamicParameters();
        parameters.Add("@LoggedInUserId", actorUserId);
        parameters.Add("@RoleId", roleId);
        parameters.Add("@Training", request.Training);
        parameters.Add("@ProcessId", request.ProcessId);
        parameters.Add("@IsVideo", request.IsVideo, DbType.Boolean);
        parameters.Add("@VideoId", request.VideoId, DbType.String, size: 100);
        parameters.Add("@ModuleVId", request.ModuleVId);
        parameters.Add("@SubmoduleVId", request.SubmoduleVId);
        parameters.Add("@Description", request.Description, DbType.String, size: -1);
        parameters.Add("@IsFirstVideo", request.IsFirstVideo);
        // The deployed course procedure returns its ID through an output parameter.
        parameters.Add("@ResultVId", dbType: DbType.Int32, direction: ParameterDirection.Output);

        await dapperContext.ExecuteStoredProcedureNonQueryAsync(
            StoredProcedureNames.TechnicalSkills.sp_CreateTechnicalSkillsCourse_Dig,
            parameters, cancellationToken);

        var id = parameters.Get<int>("@ResultVId");
        logger.LogInformation(
            "STEP:[4] | CreateAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
            actorUserId, Activity.Current?.TraceId.ToString(), id);
        return id;
    }

    public async Task<bool> DeleteAsync(int vId, int actorUserId, int roleId,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "STEP:[3] | DeleteAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId}",
            actorUserId, Activity.Current?.TraceId.ToString(), vId);
        var affected = await Courses(vId).Where(c => c.Active != 0)
            .ExecuteUpdateAsync(setters => setters.SetProperty(c => c.Active, (int?)0), cancellationToken);
        logger.LogInformation(
            "STEP:[4] | DeleteAsync | ActorUserId: {ActorUserId} | TraceId: {TraceId} | VId: {VId} | Matched: {Matched}",
            actorUserId, Activity.Current?.TraceId.ToString(), vId, affected == 1);
        return affected == 1;
    }

}
