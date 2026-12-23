using Connect.Application.DTOs.Responses.LearnHub;
using Connect.Application.Interfaces.Repositories.LearnHub;
using Connect.Domain.Entities.LearnHub;
using Connect.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Infrastructure.Repositories.LearnHub
{
    public class TechnicalSkillsProcessRepository(ConnectDBContext context,
        ILogger<TechnicalSkillsProcessRepository> logger) : ITechnicalSkillsProcessRepository
    {
        public async Task<List<TechnicalSkillsProcessResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetAllAsync | Fetching active training processes");

            var processes = await context.TechnicalSkillsMenuListMasters.AsNoTracking()
                .Where(x => x.ProcessTraining == null && x.Path == null && x.ParentId == null && x.Active != null && x.Active != 0)
                .OrderBy(x => x.Training)
                .Select(x => new TechnicalSkillsProcessResponseDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    Active = x.Active ?? 0
                }).ToListAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | GetAllAsync | Count: {Count}", processes.Count);
            return processes;
        }

        public async Task<TechnicalSkillsProcessResponseDto?> GetByIdAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | GetByIdAsync | VId: {VId}", vId);

            return await context.TechnicalSkillsMenuListMasters.AsNoTracking()
                .Where(x => x.VId == vId && x.ProcessTraining == null && x.Path == null && x.ParentId == null)
                .Select(x => new TechnicalSkillsProcessResponseDto
                {
                    VId = x.VId,
                    Training = x.Training ?? string.Empty,
                    Active = x.Active ?? 0
                }).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<TechnicalSkillsProcessResponseDto> AddAsync(string training, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | AddAsync | Creating training process");

            var entity = new TechnicalSkillsMenuListMaster
            {
                Training = training,
                ProcessTraining = null,
                Path = null,
                VideoId = null,
                VFlag = null,
                OrderId = 0,
                ModuleId = 0,
                ParentId = null,
                GrandParentId = null,
                Description = null,
                IsMail = null,
                Active = 1,
                IsCompleted = null
            };

            await context.TechnicalSkillsMenuListMasters.AddAsync(entity, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | AddAsync | Created VId: {VId}", entity.VId);
            return new TechnicalSkillsProcessResponseDto { VId = entity.VId, Training = entity.Training!, Active = 1 };
        }

        public async Task<TechnicalSkillsProcessResponseDto?> UpdateAsync(int vId, string training, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | UpdateAsync | VId: {VId}", vId);

            var entity = await context.TechnicalSkillsMenuListMasters.FirstOrDefaultAsync(x =>
                x.VId == vId && x.ProcessTraining == null && x.Path == null && x.ParentId == null &&
                x.Active != null && x.Active != 0, cancellationToken);

            if (entity is null) return null;

            entity.Training = training;
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("STEP:[2] | UpdateAsync | Updated VId: {VId}", vId);
            return new TechnicalSkillsProcessResponseDto { VId = entity.VId, Training = entity.Training, Active = entity.Active ?? 0 };
        }

        public async Task<bool> DeleteAsync(int vId, CancellationToken cancellationToken = default)
        {
            logger.LogInformation("STEP:[1] | DeleteAsync | VId: {VId}", vId);

            var entity = await context.TechnicalSkillsMenuListMasters.FirstOrDefaultAsync(x =>
                x.VId == vId && x.ProcessTraining == null && x.Path == null && x.ParentId == null, cancellationToken);

            if (entity is null) return false;

            if (entity.Active != 0)
            {
                entity.Active = 0;
                await context.SaveChangesAsync(cancellationToken);
            }

            logger.LogInformation("STEP:[2] | DeleteAsync | Deactivated VId: {VId}", vId);
            return true;
        }
    }
}
