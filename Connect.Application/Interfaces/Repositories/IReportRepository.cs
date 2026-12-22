using Connect.Application.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Connect.Application.Interfaces.Repositories
{
    public interface IReportRepository
    {
        // IReportRepository.cs: no custom type
        Task<DbDataReader?> OpenConsolidatedReportAsync(ConsolidatedReportRequestDto request, int loggedInUserId, string loggedInUserRole, CancellationToken cancellationToken);
    }
   
}
