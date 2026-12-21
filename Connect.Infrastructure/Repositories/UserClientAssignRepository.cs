using AutoMapper;
using AutoMapper.QueryableExtensions;
using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Domain.Entities;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Microsoft.EntityFrameworkCore;

namespace Connect.Infrastructure.Repositories
{
    public class UserClientAssignRepository(ConnectDBContext dbContext, IMapper mapper , DapperContext dapperContext) : IUserClientAssignRepository
    {
        public async Task<List<UserClientAssignResponseDto>> GetAllAsync( int? userId, int? clientId, bool? active, CancellationToken cancellationToken = default)
        {
            const string procedureName = StoredProcedureNames.UserClient.SP_GetUserClientAssign_Dig;

            var parameters = new
            {
                UserId = userId,
                ClientId = clientId,
                Active = active
            };

            using var results = await dapperContext.ExecuteStoredProcedureMultipleAsync(
                procedureName,
                parameters,
                cancellationToken);

            // Result Set 1: Assignment details
            var assignments = (await results
                .ReadAsync<UserClientAssignResponseDto>()).ToList();

            // Result Set 2: Client details
            var clientRows = (await results
                .ReadAsync<AssignmentClientRow>()).ToList();

            var clientLookup = clientRows
                .GroupBy(x => x.AssignmentId)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(x => new ClientInfoDto
                        {
                            Id = x.Id,
                            Name = x.Name
                        })
                        .ToList());

            foreach (var assignment in assignments)
            {
                assignment.Clients = clientLookup.TryGetValue(
                    assignment.Id,
                    out var clients)
                        ? clients
                        : [];
            }

            return assignments;
        }

        private sealed class AssignmentClientRow
        {
            public int AssignmentId { get; set; }
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        public Task<UserClientAssignResponseDto?> GetByIdAsync(int id, CancellationToken ct)
            => dbContext.UserClientAssigns
                .AsNoTracking()
                .Where(x => x.Cid == id)
                .ProjectTo<UserClientAssignResponseDto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(ct);

        public Task<UserClientAssign?> GetTrackedByIdAsync(int id, bool activeOnly, CancellationToken ct)
            => dbContext.UserClientAssigns
                .FirstOrDefaultAsync(x => x.Cid == id && (!activeOnly || x.Active == true), ct);

        public Task<bool> ExistsAsync(int userId, int? excludeId, CancellationToken ct)
         => dbContext.UserClientAssigns.AnyAsync(x =>
             x.UserId == userId &&
             x.Active == true &&
             (excludeId == null || x.Cid != excludeId), ct);

        public async Task AddAsync(UserClientAssign entity, CancellationToken ct)
            => await dbContext.UserClientAssigns.AddAsync(entity, ct);
    }
}
