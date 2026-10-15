using AutoMapper;
using Connect.Application.Common.Models;
using Connect.Application.DTOs.Requests;
using Connect.Application.Interfaces;
using Connect.Application.Interfaces.Repositories;
using Connect.Application.Interfaces.Services;
using Connect.Domain.Entities;
using System.Net;

namespace Connect.Application.Services
{
    public class ActivityService(IActivityRepository activityRepository, 
        IUnitOfWork unitOfWork, IMapper mapper) : IActivityService
    {

        public async Task<ServiceResultInfo<int>> SaveAsync(ActivitySaveRequestDto request, 
            CancellationToken cancellationToken = default)
        {
            if (request.AId < 0)
            {
                return ServiceResultInfo<int>.ErrorResult("Invalid Activity ID.", HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrWhiteSpace(request.ActivityName))
            {
                return ServiceResultInfo<int>.ErrorResult("Activity name is required.", HttpStatusCode.BadRequest);
            }

            bool isAdd = request.AId == 0;

            ActivityMaster activity;

            if (isAdd)
            {
                // ADD
                activity = mapper.Map<ActivityMaster>(request);

                activity.AddedById = request.AddedById;
                activity.AddedDate = DateTime.Today;

                activity.UpdatedById = null;
                activity.UpdatedDate = null;

                activity.Active ??= 1;

                await activityRepository.AddAsync(activity, cancellationToken);
            }
            else
            {
                // UPDATE
                var existingActivity = await activityRepository.GetByIdAsync(request.AId, cancellationToken);

                if (existingActivity == null)
                {
                    return ServiceResultInfo<int>.ErrorResult("Activity not found.", HttpStatusCode.NotFound);
                }

                // Preserve the original creation user.
                var originalAddedById = existingActivity.AddedById;

                // Map all editable fields, including user IDs.
                mapper.Map(request, existingActivity);

                // Do not change the original creator on an update.
                existingActivity.AddedById = originalAddedById;

                existingActivity.UpdatedById = request.UpdatedById;
                existingActivity.UpdatedDate = DateTime.Today;

                activity = existingActivity;
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return ServiceResultInfo<int>.SuccessResult(
                isAdd
                    ? "Activity created successfully."
                    : "Activity updated successfully.",
                activity.AId,
                isAdd
                    ? HttpStatusCode.Created
                    : HttpStatusCode.OK);
        }
    }
}
