using Connect.Domain.Entities.LearnHub.SoftSkills;

namespace Connect.Application.Interfaces.Repositories.LearnHub.SoftSkills
{
    public interface ISoftSkillsSidebarRepository
    {
        Task<List<TdsMenuListMaster>> GetSidebarAsync(CancellationToken cancellationToken = default);
    }
}
