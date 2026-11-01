using Connect.Application.DTOs.Responses;
using Connect.Application.Interfaces.Repositories;
using Connect.Infrastructure.Data;
using Connect.Infrastructure.StoredProcedures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Connect.Infrastructure.Repositories
{
    public class LoginHistoryRepository(ConnectDBContext context) : ILoginHistoryRepository
    {
        public async Task<List<LoginHistoryResponseDto>> GetByUidAsync(int uid, CancellationToken cancellationToken = default)
        {
            return await context.LoginHistories
       .AsNoTracking()
       .Where(h => h.Userid == uid)
       .Select(h => new LoginHistoryResponseDto
       {
           Lid = h.Lid,
           Username = h.Username,
           IpAddress = h.IpAddress,
           Country = h.Country,
           City = h.City,
           PostalCode = h.PostalCode,
           Network = h.Network,
           Connectiontype = h.Connectiontype,
           UserType = h.UserType,
           ISP = h.ISP,
           TimeZone = h.TimeZone
           // add the remaining DTO properties here
       })
       .ToListAsync(cancellationToken);

           
        }
    }
}
