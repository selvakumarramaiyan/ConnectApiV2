using Connect.Application.DTOs.Common;
using System.Data.Common;

namespace Connect.Application.DTOs.Responses
{
    public sealed class UtilizationReportStreamDto(DbDataReader reader,string fileName) : IReportStreamDto
    {
        public DbDataReader Reader => reader;

        public string FileName => fileName;

        public ValueTask DisposeAsync() => reader.DisposeAsync();
    }
}
