using System.Data;

namespace Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills
{
    public interface ISoftSkillsDashboardRepository
    {
        Task<DataSet> GetDashboardAsync(int userId, int trackedProcessId, CancellationToken cancellationToken = default);
    }
}
