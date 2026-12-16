using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests.LearnHub;
using Connect.Application.DTOs.Responses;
using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Application.Interfaces.Services;
using Connect.Application.Interfaces.Services.LearnHub;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub
{
    public class SoftSkillsArchiveService(ISoftSkillsArchiveRepository archiveRepository, IFileStorageService fileStorageService,
        IConfiguration configuration, ILogger<SoftSkillsArchiveService> logger) : ISoftSkillsArchiveService
    {
        private const long MaxPdfSize = 20L * 1024 * 1024;
        private readonly string _archivesFolder = GetConfiguredArchivesFolder(configuration);


        public async Task<ServiceResultInfo<PagedResponseDto<SoftSkillsArchiveResponseDto>>>
            GetGridAsync(
                int page,
                int pageSize,
                string? search,
                string? sortBy,
                string? sortDirection,
                bool? active,
                CancellationToken cancellationToken = default)
        {
            const string operationName = nameof(GetGridAsync);

            page = Math.Max(page, 1);
            pageSize = Math.Clamp(pageSize, 1, 1000);

            search = string.IsNullOrWhiteSpace(search)
                ? null
                : search.Trim();

            if (search?.Length > 200)
                return ServiceResultInfo<PagedResponseDto<SoftSkillsArchiveResponseDto>>.ErrorResult("Search cannot exceed 200 characters.", HttpStatusCode.BadRequest);

            string[] allowedSortColumns =
            [
                "DownId",
                "MeetingName",
                "SubjectName",
                "FileName",
                "OrderNo",
                "CreatedDate",
                "CreatedBy",
                "HasFile",
                "Active"
            ];

            sortBy = allowedSortColumns.FirstOrDefault(x =>
                string.Equals(x, sortBy, StringComparison.OrdinalIgnoreCase))
                ?? "DownId";

            sortDirection = string.Equals(
                sortDirection, "DESC", StringComparison.OrdinalIgnoreCase)
                ? "DESC"
                : "ASC";

            logger.LogInformation(
                "STEP:[1] | {Operation} | Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, SortDirection: {SortDirection}, Active: {Active}",
                operationName, page, pageSize, sortBy, sortDirection, active);

            return await ServiceExecutionHelper.ExecuteServiceCallAsync<
                PagedResponseDto<SoftSkillsArchiveResponseDto>>(
                dbCall: ct => archiveRepository.GetGridAsync(
                    page,
                    pageSize,
                    search,
                    sortBy,
                    sortDirection,
                    active,
                    ct),

                resultHandler: data =>
                    ServiceResultInfo<PagedResponseDto<SoftSkillsArchiveResponseDto>>
                        .SuccessResult(
                            "Soft Skills archives grid retrieved successfully.",
                            data,
                            HttpStatusCode.OK),

                logger: logger,
                operationName: operationName,
                logContext: new
                {
                    Page = page,
                    PageSize = pageSize,
                    SortBy = sortBy,
                    SortDirection = sortDirection,
                    Active = active
                },
                cancellationToken: cancellationToken);
        }


        public async Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> GetByIdAsync(int downId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | DownId: {DownId}", downId);
            if (downId <= 0) return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult("A valid archive ID is required.");
            var archive = await archiveRepository.GetByIdAsync(downId, cancellationToken);
            if (archive is null) return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult("Archive not found.", HttpStatusCode.NotFound);
            logger.LogInformation("STEP:[2] | GetByIdAsync | Completed. DownId: {DownId}", downId);
            return ServiceResultInfo<SoftSkillsArchiveResponseDto>.SuccessResult("Soft Skills archive retrieved successfully.", archive);
        }

        public async Task<ServiceResultInfo<SoftSkillsArchiveResponseDto>> SaveArchiveAsync(SaveSoftSkillsArchiveRequestDto request,
            string actorUserName, SoftSkillsArchiveUploadRequest? upload, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | SaveArchiveAsync | DownId: {DownId}, HasFile: {HasFile}", request?.DownId, upload is not null);
            var validation = ValidateArchive(request, actorUserName);
            if (validation is not null) return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult(validation);
            if (request!.DownId == 0 && upload is null)
                return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult("Please select a PDF file.");
            if (upload is not null && request.Active != 1)
                return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult("An archive must be active when uploading a PDF.");

            SoftSkillsArchiveFileInfoDto? previous = null;
            if (request.DownId > 0)
            {
                previous = await archiveRepository.GetFileInfoAsync(request.DownId, cancellationToken);
                if (previous is null) return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult("Archive not found.", HttpStatusCode.NotFound);
                if (upload is not null && previous.Active != 1)
                    return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult("Inactive archives cannot accept PDF uploads.");
            }

            if (upload is null)
            {
                var updated = await archiveRepository.SaveArchiveAsync(request, actorUserName, null, null, null, cancellationToken);
                if (updated is null) return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult("Archive not found.", HttpStatusCode.NotFound);
                logger.LogInformation("STEP:[2] | SaveArchiveAsync | Metadata updated. DownId: {DownId}", updated.DownId);
                return ServiceResultInfo<SoftSkillsArchiveResponseDto>.SuccessResult("Soft Skills archive updated successfully.", updated);
            }

            var fileNameError = ValidatePdfName(upload.OriginalFileName, out var displayName);
            if (fileNameError is not null) return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult(fileNameError);
            var pdfResult = await ReadAndValidatePdfAsync(upload, cancellationToken);
            if (!pdfResult.Success || pdfResult.Data is null)
                return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult(pdfResult.Message);

            await using var pdf = pdfResult.Data;
            var physicalName = $"{Guid.NewGuid():N}.pdf";
            var expectedPath = $"~/{_archivesFolder}/{physicalName}";
            var committed = false;
            logger.LogInformation("STEP:[2] | SaveArchiveAsync | PDF validated. DownId: {DownId}, Size: {Size}", request.DownId, pdf.Length);

            try
            {
                pdf.Position = 0;
                var storedPath = await fileStorageService.SaveAsync(_archivesFolder, physicalName, pdf, cancellationToken);
                if (!string.Equals(storedPath, expectedPath, StringComparison.Ordinal))
                    throw new InvalidOperationException("Unexpected file path returned by storage service.");
                logger.LogInformation("STEP:[3] | SaveArchiveAsync | PDF uploaded. DownId: {DownId}", request.DownId);

                var saved = await archiveRepository.SaveArchiveAsync(request, actorUserName, displayName, storedPath,
                    previous?.FilePath, cancellationToken);
                if (saved is null)
                    return ServiceResultInfo<SoftSkillsArchiveResponseDto>.ErrorResult("Archive was modified during upload. Please retry.", HttpStatusCode.Conflict);

                committed = true;
                logger.LogInformation("STEP:[4] | SaveArchiveAsync | Database saved. DownId: {DownId}", saved.DownId);
                return ServiceResultInfo<SoftSkillsArchiveResponseDto>.SuccessResult(
                    request.DownId == 0 ? "Soft Skills archive created successfully." : "Soft Skills archive updated successfully.",
                    saved, request.DownId == 0 ? HttpStatusCode.Created : HttpStatusCode.OK);
            }
            finally
            {
                if (!committed)
                {
                    logger.LogWarning("STEP:[5] | SaveArchiveAsync | Removing uncommitted PDF. DownId: {DownId}", request.DownId);
                    fileStorageService.Delete(expectedPath);
                }
            }
        }

        public async Task<ServiceResultInfo<bool>> DeleteArchiveAsync(int downId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteArchiveAsync | DownId: {DownId}", downId);
            if (downId <= 0) return ServiceResultInfo<bool>.ErrorResult("A valid archive ID is required.");
            var deleted = await archiveRepository.DeleteArchiveAsync(downId, cancellationToken);
            if (!deleted) return ServiceResultInfo<bool>.ErrorResult("Archive not found.", HttpStatusCode.NotFound);
            logger.LogInformation("STEP:[2] | DeleteArchiveAsync | Completed. DownId: {DownId}", downId);
            return ServiceResultInfo<bool>.SuccessResult("Soft Skills archive deleted successfully.", true);
        }

        public async Task<ServiceResultInfo<SoftSkillsArchiveFileResponseDto>> GetArchiveFileResultAsync(int downId,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetArchiveFileResultAsync | DownId: {DownId}", downId);
            if (downId <= 0) return ServiceResultInfo<SoftSkillsArchiveFileResponseDto>.ErrorResult("A valid archive ID is required.");
            var archive = await archiveRepository.GetFileInfoAsync(downId, cancellationToken);
            if (archive is null || archive.Active != 1)
                return ServiceResultInfo<SoftSkillsArchiveFileResponseDto>.ErrorResult("Active archive not found.", HttpStatusCode.NotFound);
            var path = NormalizeArchivePath(archive.FilePath);
            if (path is null) return ServiceResultInfo<SoftSkillsArchiveFileResponseDto>.ErrorResult("No valid PDF file is configured for this archive.", HttpStatusCode.NotFound);
            var stream = fileStorageService.OpenRead(path);
            if (stream is null) return ServiceResultInfo<SoftSkillsArchiveFileResponseDto>.ErrorResult("Archive PDF file was not found.", HttpStatusCode.NotFound);
            logger.LogInformation("STEP:[2] | GetArchiveFileResultAsync | File ready. DownId: {DownId}", downId);
            return ServiceResultInfo<SoftSkillsArchiveFileResponseDto>.SuccessResult("Archive PDF retrieved successfully.",
                new SoftSkillsArchiveFileResponseDto(stream, GetDownloadFileName(archive.FileName, downId)));
        }

        private static string? ValidateArchive(SaveSoftSkillsArchiveRequestDto? request, string actorUserName)
        {
            if (request is null) return "Archive details are required.";
            if (request.DownId < 0) return "Archive ID cannot be negative.";
            if (string.IsNullOrWhiteSpace(request.MeetingName) || string.IsNullOrWhiteSpace(request.SubjectName))
                return "Training Name and Subject Name are required.";
            if (request.MeetingName.Trim().Length > 500 || request.SubjectName.Trim().Length > 500)
                return "Training Name and Subject Name cannot exceed 500 characters.";
            if (request.OrderNo < 0) return "Order number cannot be negative.";
            if (request.Active is not (0 or 1)) return "Active must be 0 or 1.";
            if (string.IsNullOrWhiteSpace(actorUserName)) return "Authenticated username is required.";
            return null;
        }

        private static string? ValidatePdfName(string? originalName, out string? displayName)
        {
            displayName = null;
            if (string.IsNullOrWhiteSpace(originalName)) return "PDF filename is required.";
            var fileName = originalName.Replace('\\', '/').Split('/').Last();
            if (!IsSafePdfFileName(fileName)) return "Only valid PDF filenames are allowed.";
            displayName = Path.GetFileNameWithoutExtension(fileName).Trim();
            if (displayName.Length is < 1 or > 100) return "PDF filename must contain 1 to 100 characters.";
            return null;
        }

        private static async Task<ServiceResultInfo<MemoryStream>> ReadAndValidatePdfAsync(SoftSkillsArchiveUploadRequest upload,
            CancellationToken cancellationToken)
        {
            if (upload.Content is null || upload.Length <= 0 || upload.Length > MaxPdfSize)
                return ServiceResultInfo<MemoryStream>.ErrorResult("PDF file size must be between 1 byte and 20 MB.");
            var buffer = new MemoryStream();
            var chunk = new byte[81920];
            long totalBytes = 0;
            while (true)
            {
                var read = await upload.Content.ReadAsync(chunk.AsMemory(), cancellationToken);
                if (read == 0) break;
                totalBytes += read;
                if (totalBytes > MaxPdfSize)
                {
                    await buffer.DisposeAsync();
                    return ServiceResultInfo<MemoryStream>.ErrorResult("PDF file size cannot exceed 20 MB.");
                }
                await buffer.WriteAsync(chunk.AsMemory(0, read), cancellationToken);
            }
            if (totalBytes != upload.Length || totalBytes < 5)
            {
                await buffer.DisposeAsync();
                return ServiceResultInfo<MemoryStream>.ErrorResult("Uploaded PDF size is invalid.");
            }
            buffer.Position = 0;
            var header = new byte[5];
            await buffer.ReadExactlyAsync(header, cancellationToken);
            if (!header.AsSpan().SequenceEqual("%PDF-"u8))
            {
                await buffer.DisposeAsync();
                return ServiceResultInfo<MemoryStream>.ErrorResult("The uploaded file is not a valid PDF.");
            }
            buffer.Position = 0;
            return ServiceResultInfo<MemoryStream>.SuccessResult("PDF validated.", buffer);
        }

        private string? NormalizeArchivePath(string? storedPath)
        {
            if (string.IsNullOrWhiteSpace(storedPath)) return null;
            var path = storedPath.Trim().Replace('\\', '/');
            var prefix = $"~/{_archivesFolder}/";
            if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return null;
            var fileName = path[prefix.Length..];
            return IsSafePdfFileName(fileName) ? $"{prefix}{fileName}" : null;
        }

        private static bool IsSafePdfFileName(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || fileName is "." or ".." || fileName.EndsWith(' ') ||
                fileName.EndsWith('.') || fileName.Any(char.IsControl)) return false;
            if (fileName.IndexOfAny(['/', '\\', ':', '*', '?', '"', '<', '>', '|']) >= 0) return false;
            return string.Equals(Path.GetExtension(fileName), ".pdf", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetDownloadFileName(string? fileName, int downId)
        {
            var name = string.IsNullOrWhiteSpace(fileName) ? $"Archive-{downId}" : fileName.Trim();
            name = new string(name.Where(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_' or '.' or '(' or ')').ToArray()).Trim(' ', '.');
            if (string.IsNullOrWhiteSpace(name)) name = $"Archive-{downId}";
            return name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? name : name + ".pdf";
        }

        private static string GetConfiguredArchivesFolder(IConfiguration configuration)
        {
            var folder = configuration["FileStorage:SoftSkillsArchivesPath"];
            if (string.IsNullOrWhiteSpace(folder)) throw new InvalidOperationException("Soft Skills Archives storage path is not configured.");
            folder = folder.Trim().Replace('\\', '/');
            if (folder.StartsWith('/') || folder.EndsWith('/') || Path.IsPathRooted(folder))
                throw new InvalidOperationException("Archives storage folder must be a relative path.");
            var parts = folder.Split('/');
            if (parts.Any(part => string.IsNullOrWhiteSpace(part) || part is "." or ".." || part.Contains(':') || part.Any(char.IsControl)))
                throw new InvalidOperationException("Invalid Soft Skills Archives storage configuration.");
            return folder;
        }
    }
}
