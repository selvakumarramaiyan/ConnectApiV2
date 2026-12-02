using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Domain.Entities.LearnHub.SoftSkills;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Connect.Infrastructure.Repositories.LearnHub.SoftSkills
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
            string actorUserName, CancellationToken cancellationToken = default)
        {
            var isAdd = request.DownId == 0;

            logger.LogInformation(
                "STEP:[1] | SaveArchiveAsync | Mode: {Mode}, DownId: {DownId}, Actor: {Actor}",
                isAdd ? "Add" : "Update",
                request.DownId,
                actorUserName);

            SoftSkillsArchive archive;

            if (isAdd)
            {
                archive = new SoftSkillsArchive
                {
                    MeetingName = request.MeetingName.Trim(),
                    SubjectName = request.SubjectName.Trim(),
                    OrderNo = request.OrderNo,
                    Notes = request.Notes?.Trim(),
                    Active = request.Active,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = actorUserName,

                    // Populated by the later PDF upload API.
                    Filename = null,
                    FilePath = null
                };

                await context.SoftSkillsArchives.AddAsync(
                    archive,
                    cancellationToken);
            }
            else
            {
                var existing = await context.SoftSkillsArchives
                    .FirstOrDefaultAsync(
                        x => x.DownID == request.DownId,
                        cancellationToken);

                if (existing is null)
                {
                    logger.LogWarning(
                        "STEP:[2] | SaveArchiveAsync | Archive not found. DownId: {DownId}",
                        request.DownId);

                    return null;
                }

                archive = existing;

                archive.MeetingName = request.MeetingName.Trim();
                archive.SubjectName = request.SubjectName.Trim();
                archive.OrderNo = request.OrderNo;
                archive.Notes = request.Notes?.Trim();
                archive.Active = request.Active;

                // Preserve file information on metadata updates.
                // Filename and FilePath are not modified.

                // Preserve original creation details.
                // CreatedBy and CreatedDate are not modified.
            }

            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation(
                "STEP:[3] | SaveArchiveAsync | Mode: {Mode}, Saved DownId: {DownId}",
                isAdd ? "Add" : "Update",
                archive.DownID);

            return new SoftSkillsArchiveResponseDto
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
        }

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

        // UPDATE FILENAME AND FILEPATH
        public async Task<bool> UpdateArchiveFileAsync(int downId, string? expectedFilePath,
            string fileName, string storedPath, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | UpdateArchiveFileAsync | DownId: {DownId}", downId);

            // ExecuteUpdateAsync performs an atomic conditional UPDATE.
            // If another request replaced the file first, no row is changed.
            var affectedRows = await context.SoftSkillsArchives
                .Where(x =>
                    x.DownID == downId &&
                    x.Active == 1 &&
                    x.FilePath == expectedFilePath)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Filename, fileName)
                    .SetProperty(x => x.FilePath, storedPath),
                    cancellationToken);

            logger.LogInformation("STEP:[2] | UpdateArchiveFileAsync | DownId: {DownId}, AffectedRows: {AffectedRows}", downId, affectedRows);

            return affectedRows == 1;
        }
    }
}
