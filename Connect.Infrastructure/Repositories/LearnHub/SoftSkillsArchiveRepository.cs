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
using System.Data;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class SoftSkillsArchiveRepository(ConnectDBContext context, DapperContext dapperContext,
        ILogger<SoftSkillsArchiveRepository> logger) : ISoftSkillsArchiveRepository
    {

        public async Task<PagedResponseDto<SoftSkillsArchiveResponseDto>> GetGridAsync(
            int page,
            int pageSize,
            string? search,
            string? sortBy,
            string? sortDirection,
            bool? active,
            CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            logger.LogInformation(
                "STEP:[1] | {Operation} | Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, SortDirection: {SortDirection}",
                operationName, page, pageSize, sortBy, sortDirection);

            var parameters = new DynamicParameters();

            parameters.Add("@Page", page, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@Search", search, DbType.String, size: 200);
            parameters.Add("@SortBy", sortBy, DbType.String, size: 50);
            parameters.Add("@SortDirection", sortDirection, DbType.String, size: 4);
            parameters.Add("@Active", active ?? null, DbType.Boolean);

            using var result = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                StoredProcedureNames.SoftSkills.sp_GetSoftSkillsArchivesGrid_Dig,
                parameters,
                cancellationToken);

            // Result 1: Archive records
            var items = (await result.ReadAsync<SoftSkillsArchiveResponseDto>())
                .ToList();

            // Result 2: Total count
            var totalCount = await result.ReadSingleAsync<int>();

            // Result 3: Grid columns
            var columns = (await result.ReadAsync<GridColumnDto>())
                .ToList();

            // Result 4: Grid actions
            var actionRows = (await result.ReadAsync<GridActionRow>())
                .ToList();

            var actions = actionRows.Select(x => new GridActionDto
            {
                FieldName = x.FieldName,
                Label = x.Label,
                Type = x.Type,
                Method = x.Method,
                Variant = x.Variant ?? string.Empty,
                Icon = x.Icon ?? string.Empty,
                CssClass = x.CssClass,
                Width = x.Width,
                DateFormat = x.DateFormat,
                HideWhen = string.IsNullOrWhiteSpace(x.HideWhenField)
                    ? null
                    : new ActionHideWhenDto
                    {
                        Field = x.HideWhenField,
                        Value = x.HideWhenEquals
                    }
            }).ToList();

            // Result 5: Grid filters
            var filterRows = (await result.ReadAsync<GridFilterRow>())
                .ToList();

            var filters = filterRows.Select(x => new GridFilterDto
            {
                Field = x.Field,
                Label = x.Label,
                InputType = x.InputType,
                Format = x.Format,
                DropdownFunction = x.DropdownFunction,
                IsRequired = x.IsRequired,
                DefaultValue = x.DefaultValue
            }).ToList();

            logger.LogInformation(
                "STEP:[2] | {Operation} | Items: {Items}, TotalCount: {TotalCount}, Columns: {Columns}, Actions: {Actions}, Filters: {Filters}",
                operationName, items.Count, totalCount,
                columns.Count, actions.Count, filters.Count);

            return new PagedResponseDto<SoftSkillsArchiveResponseDto>
            {
                Items = items,
                Columns = columns,
                Actions = actions,
                Filters = filters,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }


        public async Task<SoftSkillsArchiveResponseDto?> GetByIdAsync(int downId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | DownId: {DownId}", downId);

            // No Active filter: admins can edit inactive records.
            var archive = await context.SoftSkillsArchives
                .AsNoTracking()
                .Where(x => x.DownID == downId)
                .Select(x => new SoftSkillsArchiveResponseDto
                {
                    DownId = x.DownID,
                    MeetingName = x.MeetingName ?? string.Empty,
                    SubjectName = x.SubjectName ?? string.Empty,
                    FileName = x.Filename ?? string.Empty,
                    OrderNo = x.OrderNo,
                    CreatedDate = x.CreatedDate,
                    CreatedBy = x.CreatedBy ?? string.Empty,
                    Notes = x.Notes,
                    Active = x.Active ?? 0,
                    HasFile = x.FilePath != null && x.FilePath != ""
                })
                .FirstOrDefaultAsync(cancellationToken);

            logger.LogInformation(
                "STEP:[2] | GetByIdAsync | DownId: {DownId}, Found: {Found}",
                downId,
                archive is not null);

            return archive;
        }

        public async Task<SoftSkillsArchiveResponseDto?> SaveArchiveAsync(SaveSoftSkillsArchiveRequestDto request,
            string actorUserName, string? fileName, string? storedPath, string? expectedFilePath, CancellationToken cancellationToken = default)
        {
            var isAdd = request.DownId == 0;

            logger.LogInformation(
                "STEP:[1] | SaveArchiveAsync | Mode: {Mode}, DownId: {DownId}, HasFile: {HasFile}",
                isAdd ? "Add" : "Update", request.DownId, storedPath is not null);

            if (isAdd)
            {
                var archive = new SoftSkillsArchive
                {
                    MeetingName = request.MeetingName.Trim(),
                    SubjectName = request.SubjectName.Trim(),
                    OrderNo = request.OrderNo,
                    Notes = request.Notes?.Trim(),
                    Active = request.Active,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = actorUserName,
                    Filename = fileName,
                    FilePath = storedPath
                };

                await context.SoftSkillsArchives.AddAsync(archive, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);

                logger.LogInformation("STEP:[2] | SaveArchiveAsync | Created DownId: {DownId}", archive.DownID);
                return MapArchive(archive);
            }

            var query = context.SoftSkillsArchives.Where(x => x.DownID == request.DownId);

            if (storedPath is not null)
                query = query.Where(x => x.Active == 1 && x.FilePath == expectedFilePath);

            var affected = storedPath is null
                ? await query.ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.MeetingName, request.MeetingName.Trim())
                    .SetProperty(x => x.SubjectName, request.SubjectName.Trim())
                    .SetProperty(x => x.OrderNo, request.OrderNo)
                    .SetProperty(x => x.Notes, request.Notes == null ? null : request.Notes.Trim())
                    .SetProperty(x => x.Active, request.Active), cancellationToken)
                : await query.ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.MeetingName, request.MeetingName.Trim())
                    .SetProperty(x => x.SubjectName, request.SubjectName.Trim())
                    .SetProperty(x => x.OrderNo, request.OrderNo)
                    .SetProperty(x => x.Notes, request.Notes == null ? null : request.Notes.Trim())
                    .SetProperty(x => x.Active, request.Active)
                    .SetProperty(x => x.Filename, fileName)
                    .SetProperty(x => x.FilePath, storedPath), cancellationToken);

            logger.LogInformation(
                "STEP:[2] | SaveArchiveAsync | DownId: {DownId}, AffectedRows: {AffectedRows}",
                request.DownId, affected);

            return affected == 1 ? await GetByIdAsync(request.DownId, cancellationToken) : null;
        }

        private static SoftSkillsArchiveResponseDto MapArchive(SoftSkillsArchive archive) => new()
        {
            DownId = archive.DownID,
            MeetingName = archive.MeetingName ?? string.Empty,
            SubjectName = archive.SubjectName ?? string.Empty,
            FileName = archive.Filename ?? string.Empty,
            OrderNo = archive.OrderNo,
            CreatedDate = archive.CreatedDate,
            CreatedBy = archive.CreatedBy ?? string.Empty,
            Notes = archive.Notes,
            Active = archive.Active ?? 0,
            HasFile = !string.IsNullOrWhiteSpace(archive.FilePath)
        };

        public async Task<bool> DeleteArchiveAsync(int downId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteArchiveAsync | DownId: {DownId}", downId);

            var archive = await context.SoftSkillsArchives.FirstOrDefaultAsync(x => x.DownID == downId, cancellationToken);

            if (archive is null)
            {
                logger.LogWarning("STEP:[2] | DeleteArchiveAsync | Archive not found. DownId: {DownId}", downId);

                return false;
            }

            // Already deleted: treat as successful for idempotency.
            if (archive.Active == 0)
            {
                logger.LogInformation("STEP:[2] | DeleteArchiveAsync | Archive already inactive. DownId: {DownId}", downId);
                return true;
            }

            // Soft delete - retain database record and PDF.
            archive.Active = 0;

            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("STEP:[3] | DeleteArchiveAsync | Archive deactivated. DownId: {DownId}", downId);
            return true;
        }

        // GET ARCHIVE FILE INFORMATION
        public async Task<SoftSkillsArchiveFileInfoDto?> GetFileInfoAsync(int downId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetFileInfoAsync | DownId: {DownId}", downId);

            var result = await context.SoftSkillsArchives
                .AsNoTracking()
                .Where(x => x.DownID == downId)
                .Select(x => new SoftSkillsArchiveFileInfoDto
                {
                    DownId = x.DownID,
                    FileName = x.Filename,
                    FilePath = x.FilePath,
                    Active = x.Active
                })
                .FirstOrDefaultAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetFileInfoAsync | DownId: {DownId}, Found: {Found}",
                downId, result is not null);

            return result;
        }
    }
}
