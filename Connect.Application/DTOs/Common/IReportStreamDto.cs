using System.Data.Common;

namespace Connect.Application.DTOs.Common
{
    public interface IReportStreamDto : IAsyncDisposable
    {
        DbDataReader Reader { get; }
        string FileName { get; }
    }
}
