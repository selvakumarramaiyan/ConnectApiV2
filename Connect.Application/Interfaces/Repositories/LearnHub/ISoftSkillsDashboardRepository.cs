using System.Data;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsDashboardRepository
    {
        Task<DataSet> GetDashboardAsync(int userId, int trackedProcessId, CancellationToken cancellationToken = default);
    }
}
