using Connect.Application.Common.Helpers;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Responses.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Application.Interfaces.Services.LearnHub.SoftSkills;
using Microsoft.Extensions.Logging;
using System.Net;

namespace Connect.Application.Services.LearnHub.SoftSkills
{
    public class SoftSkillsDashboardService(ISoftSkillsDashboardRepository dashboardRepository, 
        ILogger<SoftSkillsDashboardService> logger) : ISoftSkillsDashboardService
    {
        private const int TrackedProcessId = 19;

        public async Task<ServiceResultInfo<SoftSkillsDashboardResponseDto>> GetDashboardAsync(int actorUserId,
            bool isSuperAdmin, int? selectedUserId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "STEP:[1] | GetDashboard | ActorUserId: {ActorUserId}, IsSuperAdmin: {IsSuperAdmin}, SelectedUserId: {SelectedUserId}",
                actorUserId, isSuperAdmin, selectedUserId);

            if (actorUserId <= 0)
            {
                return ServiceResultInfo<SoftSkillsDashboardResponseDto>
                    .ErrorResult("Invalid authenticated user.", HttpStatusCode.Unauthorized);
            }

            int targetUserId;

            if (isSuperAdmin)
            {
                if (!selectedUserId.HasValue || selectedUserId.Value <= 0)
                {
                    logger.LogWarning(
                        "STEP:[2] | GetDashboard | SuperAdmin did not select a valid user. ActorUserId: {ActorUserId}",
                        actorUserId);

                    return ServiceResultInfo<SoftSkillsDashboardResponseDto>
                        .ErrorResult("Please select a user.", HttpStatusCode.BadRequest);
                }

                targetUserId = selectedUserId.Value;
            }
            else
            {
                if (selectedUserId.HasValue &&
                    selectedUserId.Value != actorUserId)
                {
                    logger.LogWarning(
                        "STEP:[2] | GetDashboard | Unauthorized user selection. ActorUserId: {ActorUserId}, SelectedUserId: {SelectedUserId}",
                        actorUserId, selectedUserId);

                    return ServiceResultInfo<SoftSkillsDashboardResponseDto>
                        .ErrorResult(
                            "You cannot access another user's dashboard.",
                            HttpStatusCode.Forbidden);
                }

                targetUserId = actorUserId;
            }

            var dataSet = await dashboardRepository.GetDashboardAsync(targetUserId, TrackedProcessId, cancellationToken);

            var summaries = ServiceExecutionHelper.ConvertToList<SoftSkillsDashboardResponseDto>(dataSet.Tables[0]);
            var videos = ServiceExecutionHelper.ConvertToList<SoftSkillsDashboardVideoResponseDto>(dataSet.Tables[1]);

            if (summaries.Count == 0)
            {
                logger.LogWarning("STEP:[4] | GetDashboard | No dashboard summary returned. TargetUserId: {TargetUserId}", targetUserId);
                return ServiceResultInfo<SoftSkillsDashboardResponseDto>.ErrorResult("Dashboard data not found.", HttpStatusCode.NotFound);
            }

            var response = summaries[0];
            response.Videos = videos;

            logger.LogInformation(
                "STEP:[5] | GetDashboard | Dashboard retrieved. ActorUserId: {ActorUserId}, TargetUserId: {TargetUserId}, Required: {Required}, Completed: {Completed}, Pending: {Pending}, VideoCount: {VideoCount}",
                actorUserId, targetUserId, response.RequiredVideos, response.CompletedVideos, response.PendingVideos, videos.Count);

            return ServiceResultInfo<SoftSkillsDashboardResponseDto>.SuccessResult("Soft Skills dashboard retrieved successfully.",
                    response, HttpStatusCode.OK);
        }
    }
}
