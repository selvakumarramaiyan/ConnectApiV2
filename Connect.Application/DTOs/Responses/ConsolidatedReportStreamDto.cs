using Connect.Application.DTOs.Common;
using System.Data.Common;
namespace Connect.Application.DTOs.Responses
{
    // Holds the open reader (already on the first row) and the download file name
    public sealed class ConsolidatedReportStreamDto( DbDataReader reader, string fileName) : IReportStreamDto
    {
        public DbDataReader Reader => reader;

        public string FileName => fileName;

        public ValueTask DisposeAsync() => reader.DisposeAsync();
    }
}
