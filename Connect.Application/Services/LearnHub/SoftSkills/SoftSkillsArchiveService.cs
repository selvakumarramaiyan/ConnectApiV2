using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub.SoftSkills;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub.SoftSkills
{
    public class SoftSkillsArchiveService(ISoftSkillsArchiveRepository archiveRepository, IFileStorageService fileStorageService,
        IConfiguration configuration, ILogger<SoftSkillsArchiveService> logger) : ISoftSkillsArchiveService
    {
        private const long MaxPdfSize = 20L * 1024 * 1024;
        private readonly string _archivesFolder = GetConfiguredArchivesFolder(configuration);

        private static string GetConfiguredArchivesFolder(
            IConfiguration configuration)
        {
            var folder = configuration["FileStorage:SoftSkillsArchivesPath"];

            if (string.IsNullOrWhiteSpace(folder))
            {
                throw new InvalidOperationException("Soft Skills Archives storage path is not configured.");
            }

            folder = folder.Trim().Replace('\\', '/');

            if (folder.StartsWith('/') || folder.EndsWith('/') || Path.IsPathRooted(folder))
            {
                throw new InvalidOperationException("Archives storage folder must be a relative path.");
            }

            var segments = folder.Split('/');

            if (segments.Any(segment => string.IsNullOrWhiteSpace(segment) || segment is "." or ".." || segment.Contains(':') || segment.Any(char.IsControl)))
            {
                throw new InvalidOperationException("Invalid Soft Skills Archives storage configuration.");
            }

            return folder;
        }
        public async Task<ServiceResultInfo<List<SoftSkillsArchiveResponseDto>>> GetArchivesAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetArchivesAsync | Service started.");

            var archives = await archiveRepository.GetArchivesAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetArchivesAsync | Retrieved {Count} archives.", archives.Count);

            return ServiceResultInfo<List<SoftSkillsArchiveResponseDto>>
                .SuccessResult("Soft Skills archives retrieved successfully.", archives, HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> GetByIdAsync(int downId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | DownId: {DownId}", downId);

            if (downId <= 0)
            {
                throw new ArgumentException("A valid archive ID is required.", nameof(downId));
            }

            var archive = await archiveRepository.GetByIdAsync(downId, cancellationToken);

            if (archive is null)
            {
                logger.LogWarning("STEP:[2] | GetByIdAsync | Archive not found. DownId: {DownId}", downId);

                throw new KeyNotFoundException($"Archive ID {downId} was not found.");
            }

            logger.LogInformation("STEP:[3] | GetByIdAsync | Archive retrieved. DownId: {DownId}", downId);

            return ServiceResultInfo<SoftSkillsArchiveResponseDto>.SuccessResult("Soft Skills archive retrieved successfully.",
                    archive, HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> SaveArchiveAsync(SaveSoftSkillsArchiveRequestDto request,
            string actorUserName, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var isAdd = request.DownId == 0;

            logger.LogInformation("STEP:[1] | SaveArchiveAsync | Mode: {Mode}, DownId: {DownId}",
                isAdd ? "Add" : "Update", request.DownId);

            if (request.DownId < 0)
            {
                throw new ArgumentException("Archive ID cannot be negative.");
            }

            if (string.IsNullOrWhiteSpace(request.MeetingName) ||
                string.IsNullOrWhiteSpace(request.SubjectName))
            {
                throw new ArgumentException("Training Name and Subject Name are required.");
            }

            if (request.MeetingName.Trim().Length > 500 ||
                request.SubjectName.Trim().Length > 500)
            {
                throw new ArgumentException("Training Name and Subject Name cannot exceed 500 characters.");
            }

            if (request.OrderNo < 0)
            {
                throw new ArgumentException("Order number cannot be negative.");
            }

            if (request.Active is not (0 or 1))
            {
                throw new ArgumentException("Active must be 0 or 1.");
            }

            if (string.IsNullOrWhiteSpace(actorUserName))
            {
                throw new ArgumentException("Authenticated username is required.");
            }

            var archive = await archiveRepository.SaveArchiveAsync(request, actorUserName, cancellationToken);

            if (archive is null)
            {
                logger.LogWarning("STEP:[2] | SaveArchiveAsync | Archive not found. DownId: {DownId}", request.DownId);

                throw new KeyNotFoundException($"Archive ID {request.DownId} was not found.");
            }

            logger.LogInformation("STEP:[3] | SaveArchiveAsync | Completed. DownId: {DownId}, Mode: {Mode}",
                archive.DownId, isAdd ? "Add" : "Update");

            return ServiceResultInfo<SoftSkillsArchiveResponseDto>
                .SuccessResult(
                    isAdd
                        ? "Soft Skills archive created successfully."
                        : "Soft Skills archive updated successfully.",
                    archive,
                    isAdd ? HttpStatusCode.Created : HttpStatusCode.OK);
        }

        public async Task<ServiceResultInfo<bool>> DeleteArchiveAsync(int downId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteArchiveAsync | Service started. DownId: {DownId}", downId);

            if (downId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(downId), "A valid Archive ID is required.");
            }

            var deleted = await archiveRepository.DeleteArchiveAsync(downId, cancellationToken);

            if (!deleted)
            {
                logger.LogWarning("STEP:[2] | DeleteArchiveAsync | Archive not found. DownId: {DownId}", downId);

                throw new KeyNotFoundException($"Archive with ID {downId} was not found.");
            }

            logger.LogInformation("STEP:[3] | DeleteArchiveAsync | Completed. DownId: {DownId}", downId);

            return ServiceResultInfo<bool>.SuccessResult("Soft Skills archive deleted successfully.",
                true, HttpStatusCode.OK);
        }

        // ==========================================
        // UPLOAD / REPLACE ARCHIVE PDF
        // ==========================================
        public async Task<
            ServiceResultInfo<SoftSkillsArchiveResponseDto>>
            UploadArchiveFileAsync(
                int downId,
                SoftSkillsArchiveUploadRequest upload,
                CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(upload);

            logger.LogInformation(
                "STEP:[1] | UploadArchiveFileAsync | DownId: {DownId}, FileSize: {FileSize}",
                downId,
                upload.Length);

            if (downId <= 0)
            {
                throw new ArgumentException(
                    "A valid Archive ID is required.");
            }

            if (upload.Content is null ||
                upload.Length <= 0 ||
                upload.Length > MaxPdfSize)
            {
                throw new ArgumentException(
                    "PDF file size must be between 1 byte and 20 MB.");
            }

            // Validate the original filename.
            var displayFileName = GetDisplayFileName(
                upload.OriginalFileName);

            // ======================================
            // STEP 2: CHECK ARCHIVE
            // ======================================
            var archive = await archiveRepository.GetFileInfoAsync(
                downId,
                cancellationToken);

            if (archive is null)
            {
                throw new KeyNotFoundException(
                    $"Archive ID {downId} was not found.");
            }

            if (archive.Active != 1)
            {
                throw new InvalidOperationException(
                    "Inactive archives cannot accept PDF uploads.");
            }

            // ======================================
            // STEP 3: BUFFER PDF WITH SIZE LIMIT
            // ======================================
            await using var buffer = new MemoryStream();

            var chunk = new byte[81920];
            long totalBytes = 0;

            while (true)
            {
                var bytesRead = await upload.Content.ReadAsync(
                    chunk.AsMemory(),
                    cancellationToken);

                if (bytesRead == 0)
                    break;

                totalBytes += bytesRead;

                if (totalBytes > MaxPdfSize)
                {
                    throw new ArgumentException(
                        "PDF file size cannot exceed 20 MB.");
                }

                await buffer.WriteAsync(
                    chunk.AsMemory(0, bytesRead),
                    cancellationToken);
            }

            if (totalBytes != upload.Length ||
                totalBytes < 5)
            {
                throw new ArgumentException(
                    "Uploaded PDF size is invalid.");
            }

            // ======================================
            // STEP 4: VALIDATE PDF HEADER
            // ======================================
            buffer.Position = 0;

            var header = new byte[5];

            await buffer.ReadExactlyAsync(
                header,
                cancellationToken);

            if (!header.AsSpan().SequenceEqual("%PDF-"u8))
            {
                throw new ArgumentException(
                    "The uploaded file is not a valid PDF.");
            }

            buffer.Position = 0;

            logger.LogInformation(
                "STEP:[2] | UploadArchiveFileAsync | PDF validated. DownId: {DownId}, Size: {Size}",
                downId,
                totalBytes);

            // ======================================
            // STEP 5: GENERATE PHYSICAL FILENAME
            // ======================================
            var generatedFileName =
                $"{Guid.NewGuid():N}.pdf";

            // Folder comes from appsettings.json.
            var expectedStoredPath =
                $"~/{_archivesFolder}/{generatedFileName}";

            var databaseUpdated = false;

            // ======================================
            // STEP 6: SAVE PDF AND UPDATE DATABASE
            // ======================================
            try
            {
                var storedPath = await fileStorageService.SaveAsync(
                    _archivesFolder,
                    generatedFileName,
                    buffer,
                    cancellationToken);

                if (!string.Equals(
                    storedPath,
                    expectedStoredPath,
                    StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "Unexpected file path returned by storage service.");
                }

                logger.LogInformation(
                    "STEP:[3] | UploadArchiveFileAsync | File stored. DownId: {DownId}",
                    downId);

                // Conditional EF Core update prevents
                // simultaneous uploads overwriting each other.
                databaseUpdated =
                    await archiveRepository.UpdateArchiveFileAsync(
                        downId,
                        archive.FilePath,
                        displayFileName,
                        storedPath,
                        cancellationToken);

                if (!databaseUpdated)
                {
                    throw new InvalidOperationException(
                        "Archive was modified or deactivated during upload. Please retry.");
                }
            }
            catch
            {
                if (!databaseUpdated)
                {
                    try
                    {
                        // Also handles a partial SaveAsync failure.
                        fileStorageService.Delete(
                            expectedStoredPath);
                    }
                    catch (Exception cleanupError)
                    {
                        logger.LogError(
                            cleanupError,
                            "STEP:[ERROR] | UploadArchiveFileAsync | New PDF cleanup failed. DownId: {DownId}",
                            downId);
                    }
                }

                throw;
            }

            // STEP 7: CLEAN UP PREVIOUS PDF
            // Only delete earlier files generated by this
            // Archives API. Preserve migrated PDF files.
            if (IsManagedArchivePath(archive.FilePath))
            {
                try
                {
                    fileStorageService.Delete(
                        NormalizeArchivePath(
                            archive.FilePath)!);
                }
                catch (Exception cleanupError)
                {
                    logger.LogWarning(
                        cleanupError,
                        "STEP:[4] | UploadArchiveFileAsync | Old PDF cleanup failed. DownId: {DownId}",
                        downId);
                }
            }

            // STEP 8: RETURN UPDATED ARCHIVE
            var updatedArchive = await archiveRepository
                .GetByIdAsync(downId, cancellationToken);

            if (updatedArchive is null)
            {
                throw new InvalidOperationException(
                    "PDF uploaded successfully, but archive metadata could not be retrieved.");
            }

            logger.LogInformation(
                "STEP:[5] | UploadArchiveFileAsync | Completed. DownId: {DownId}",
                downId);

            return ServiceResultInfo<SoftSkillsArchiveResponseDto>
                .SuccessResult(
                    "Archive PDF uploaded successfully.",
                    updatedArchive,
                    HttpStatusCode.OK);
        }

        // GET PDF FOR VIEW / DOWNLOAD
        public async Task<SoftSkillsArchiveFileResponseDto> GetArchiveFileAsync(int downId,
                CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetArchiveFileAsync | DownId: {DownId}", downId);

            if (downId <= 0)
            {
                throw new ArgumentException("A valid Archive ID is required.");
            }

            // STEP 2: FETCH FILE METADATA
            var archive = await archiveRepository.GetFileInfoAsync(downId, cancellationToken);

            if (archive is null || archive.Active != 1)
            {
                logger.LogWarning(
                    "STEP:[2] | GetArchiveFileAsync | Active archive not found. DownId: {DownId}",
                    downId);

                throw new KeyNotFoundException($"Active Archive ID {downId} was not found.");
            }

            // STEP 3: VALIDATE STORED PATH
            var storedPath = NormalizeArchivePath(archive.FilePath);

            if (storedPath is null)
            {
                logger.LogWarning(
                    "STEP:[3] | GetArchiveFileAsync | Invalid file path. DownId: {DownId}",
                    downId);

                throw new FileNotFoundException(
                    "No valid PDF file is configured for this archive.");
            }

            // STEP 4: OPEN FILE STREAM
            var stream = fileStorageService.OpenRead(storedPath);

            if (stream is null)
            {
                logger.LogWarning(
                    "STEP:[4] | GetArchiveFileAsync | Physical file missing. DownId: {DownId}",
                    downId);

                throw new FileNotFoundException(
                    "Archive PDF file was not found.");
            }

            // STEP 5: PREPARE DOWNLOAD FILENAME
            var downloadFileName = GetDownloadFileName(archive.FileName, downId);

            logger.LogInformation(
                "STEP:[5] | GetArchiveFileAsync | File ready. DownId: {DownId}",
                downId);

            // Controller chooses inline view or download.
            return new SoftSkillsArchiveFileResponseDto(
                stream,
                downloadFileName);
        }

        // VALIDATE ORIGINAL PDF FILENAME
        private static string GetDisplayFileName(
            string originalFileName)
        {
            if (string.IsNullOrWhiteSpace(originalFileName))
            {
                throw new ArgumentException(
                    "PDF filename is required.");
            }

            // OriginalFileName comes from the browser.
            var fileName = originalFileName
                .Replace('\\', '/')
                .Split('/')
                .Last();

            if (!IsSafePdfFileName(fileName))
            {
                throw new ArgumentException(
                    "Only valid PDF filenames are allowed.");
            }

            var displayName = Path
                .GetFileNameWithoutExtension(fileName)
                .Trim();

            // Filename is nvarchar(100).
            if (string.IsNullOrWhiteSpace(displayName) ||
                displayName.Length > 100)
            {
                throw new ArgumentException(
                    "PDF filename must contain 1 to 100 characters.");
            }

            return displayName;
        }

        // VALIDATE PDF FILENAME
        private static bool IsSafePdfFileName(
            string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return false;

            if (fileName is "." or ".." ||
                fileName.EndsWith(' ') ||
                fileName.EndsWith('.') ||
                fileName.Any(char.IsControl))
            {
                return false;
            }

            // Reject directory separators and unsafe characters.
            if (fileName.IndexOfAny(
                ['/', '\\', ':', '*', '?', '"', '<', '>', '|']) >= 0)
            {
                return false;
            }

            return string.Equals(
                Path.GetExtension(fileName),
                ".pdf",
                StringComparison.OrdinalIgnoreCase);
        }

        // NORMALIZE STORED ARCHIVE PATH
        private string? NormalizeArchivePath(
            string? storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath))
                return null;

            var path = storedPath
                .Trim()
                .Replace('\\', '/');

            // Folder prefix is always generated
            // from appsettings.json.
            var configuredPrefix =
                $"~/{_archivesFolder}/";

            if (!path.StartsWith(
                configuredPrefix,
                StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var fileName = path[configuredPrefix.Length..];

            if (!IsSafePdfFileName(fileName))
                return null;

            // Return a normalized, configuration-derived path.
            return $"{configuredPrefix}{fileName}";
        }

        // IDENTIFY API-MANAGED PDF FOR CLEANUP
        private bool IsManagedArchivePath(
            string? storedPath)
        {
            var path = NormalizeArchivePath(storedPath);

            if (path is null)
                return false;

            var configuredPrefix =
                $"~/{_archivesFolder}/";

            var fileName = path[configuredPrefix.Length..];

            // Only GUID-based physical filenames generated
            // by the Archives API can be automatically deleted.
            return fileName.Length == 36 &&
                   fileName.EndsWith(
                       ".pdf",
                       StringComparison.OrdinalIgnoreCase) &&
                   Guid.TryParseExact(
                       fileName[..^4],
                       "N",
                       out _);
        }

        // BUILD SAFE BROWSER DOWNLOAD FILENAME
        private static string GetDownloadFileName(
            string? fileName,
            int downId)
        {
            var name = string.IsNullOrWhiteSpace(fileName)
                ? $"Archive-{downId}"
                : fileName.Trim();

            name = new string(
                name.Where(c =>
                    char.IsLetterOrDigit(c) ||
                    c is ' ' or '-' or '_' or '.' or '(' or ')')
                .ToArray())
                .Trim(' ', '.');

            if (string.IsNullOrWhiteSpace(name))
            {
                name = $"Archive-{downId}";
            }

            if (!name.EndsWith(
                ".pdf",
                StringComparison.OrdinalIgnoreCase))
            {
                name += ".pdf";
            }

            return name;
        }

    }
}
