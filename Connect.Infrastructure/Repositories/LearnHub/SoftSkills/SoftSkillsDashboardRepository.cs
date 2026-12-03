using Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Microsoft.Extensions.Logging;
using System.Data;

namespace Connect.Infrastructure.Repositories.LearnHub.SoftSkills
{
    public class SoftSkillsDashboardRepository(DapperContext dapperContext, ILogger<SoftSkillsDashboardRepository> logger)
            : ISoftSkillsDashboardRepository
    {
        public async Task<DataSet> GetDashboardAsync(int userId, int trackedProcessId, CancellationToken cancellationToken = default)
        {
            logger.LogDebug(
                "GetDashboardAsync | Executing SP. UserId: {UserId}, TrackedProcessId: {TrackedProcessId}",
                userId, trackedProcessId);

            var dataSet = await dapperContext.ExecuteStoredProcedureDataSetAsync(
                StoredProcedureNames.SoftSkills.sp_Get_TDS_Dashboard_Dig,
                new
                {
                    UserId = userId,
                    TrackedProcessId = trackedProcessId
                },
                cancellationToken);

            if (dataSet.Tables.Count != 2)
            {
                throw new DataException("Soft Skills dashboard SP must return two result sets.");
            }

            logger.LogDebug("GetDashboardAsync | SP completed. UserId: {UserId}, SummaryRows: {SummaryRows}, VideoRows: {VideoRows}",
                userId, dataSet.Tables[0].Rows.Count, dataSet.Tables[1].Rows.Count);

            return dataSet;
        }
    }
}
