using Connect.Domain.Entities.LearnHub;

namespace Connect.Application.Interfaces.Repositories.LearnHub
{
    public interface ISoftSkillsSidebarRepository
    {
        Task<List<TdsMenuListMaster>> GetSidebarAsync(CancellationToken cancellationToken = default);
    }
}
