using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class SoftSkillsArchiveRepository(ConnectDBContext context, 
        ILogger<SoftSkillsArchiveRepository> logger) : ISoftSkillsArchiveRepository
    {
        public async Task<List<SoftSkillsArchiveResponseDto>> GetArchivesAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetArchivesAsync | Retrieving active archives.");

            var archives = await context.SoftSkillsArchives
                .AsNoTracking()
                .Where(x => x.Active == 1)
                .OrderBy(x => x.OrderNo ?? int.MaxValue)
                .ThenByDescending(x => x.CreatedDate)
                .ThenBy(x => x.DownID)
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
                .ToListAsync(cancellationToken);

            logger.LogInformation(
                "STEP:[2] | GetArchivesAsync | Count: {Count}",
                archives.Count);

            return archives;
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
