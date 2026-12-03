using Connect.Application.DTOs.Requests.LearnHub.SoftSkills.Video;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Domain.Entities.LearnHub.SoftSkills;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories.LearnHub.SoftSkills
{
    public class SoftSkillsVideoRepository : ISoftSkillsVideoRepository
    {
        private readonly ConnectDBContext _context;
        private readonly DapperContext _dapperContext;
        private readonly IUnitOfWork _unitOfWork;

        public SoftSkillsVideoRepository(ConnectDBContext context, DapperContext dapperContext, IUnitOfWork unitOfWork)
        {
            _context = context;
            _dapperContext = dapperContext;
            _unitOfWork = unitOfWork;
        }

        // ==========================================
        // GET VIDEO DETAILS - EF CORE
        // ==========================================

        public async Task<SoftSkillsVideoDto?> GetVideoAsync(int vId, int trackedProcessId, CancellationToken cancellationToken = default)
        {
            return await _context.TdsMenuListsMaster
                .AsNoTracking()
                .Where(x =>
                    x.VId == vId &&
                    x.Active == 1 &&
                    x.VFlag == 1 &&
                    x.VideoId != null &&
                    x.VideoId != "")
                .Select(x => new SoftSkillsVideoDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    VideoId = x.VideoId!,
                    TrackCompletion =
                        x.ProcessTraining == trackedProcessId
                })
                .FirstOrDefaultAsync(cancellationToken);
        }

        // ==========================================
        // START PLAYBACK - EF CORE
        // ==========================================

        public async Task<Guid> StartPlaybackAsync(int userId, int vId, double duration, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            var playback = new TdsVideoPlaybackDig
            {
                PlaybackId = Guid.NewGuid(),
                UserId = userId,
                VId = vId,
                DurationSeconds = duration,
                LastPosition = 0,
                MaxValidatedPosition = 0,
                LastHeartbeatUtc = now,
                CreatedOnUtc = now,
                IsValid = true,
                IsCompleted = false
            };

            await _context.TdsVideoPlaybacks.AddAsync(
                playback,
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return playback.PlaybackId;
        }

        // ==========================================
        // UPDATE HEARTBEAT - DAPPER + SP
        // ==========================================

        public async Task<PlaybackValidationResponseDto?> UpdatePlaybackAsync(int userId, PlaybackHeartbeatRequestDto request, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@PlaybackId", request.Token);
            parameters.Add("@UserId", userId);
            parameters.Add("@VId", request.VId);
            parameters.Add("@CurrentTime", request.CurrentTime);

            return await _dapperContext.ExecuteStoredProcedureSingleAsync<PlaybackValidationResponseDto>(
                    StoredProcedureNames.SoftSkills.sp_Update_TDS_VideoPlayback_Dig, parameters, cancellationToken);
        }

        // ==========================================
        // COMPLETE VIDEO - DAPPER + SP
        // ==========================================

        public async Task<PlaybackCompletionResultDto?> CompletePlaybackAsync(int userId, int trackedProcessId,
                PlaybackTokenRequestDto request, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@PlaybackId", request.Token);
            parameters.Add("@UserId", userId);
            parameters.Add("@VId", request.VId);
            parameters.Add("@TrackedProcessId", trackedProcessId);

            return await _dapperContext.ExecuteStoredProcedureSingleAsync<
                    PlaybackCompletionResultDto>(StoredProcedureNames.SoftSkills.sp_Complete_TDS_VideoPlayback_Dig, parameters, cancellationToken);
        }

        // ==========================================
        // INVALIDATE PLAYBACK - EF CORE
        // ==========================================

        public async Task<bool> InvalidatePlaybackAsync(int userId, PlaybackTokenRequestDto request, CancellationToken cancellationToken = default)
        {
            var affectedRows = await _context.TdsVideoPlaybacks
                .Where(x =>
                    x.PlaybackId == request.Token &&
                    x.UserId == userId &&
                    x.VId == request.VId &&
                    x.IsValid &&
                    !x.IsCompleted)
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.IsValid, false),
                    cancellationToken);

            return affectedRows > 0;
        }

        // ==========================================
        // CERTIFICATE PROGRESS - DAPPER + SP
        // ==========================================

        public async Task<VideoCertificateProgressDto> GetCertificateProgressAsync(int userId, int trackedProcessId, CancellationToken cancellationToken = default)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@UserId", userId);
            parameters.Add("@TrackedProcessId", trackedProcessId);

            var result = await _dapperContext
                .ExecuteStoredProcedureSingleAsync<
                    VideoCertificateProgressDto>(
                    StoredProcedureNames.SoftSkills
                        .sp_Get_TDS_VideoCertificateProgress_Dig,
                    parameters,
                    cancellationToken);

            return result ?? new VideoCertificateProgressDto();
        }
    }
}
