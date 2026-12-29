using Connect.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;

namespace Connect.Application.DTOs.Responses
{
    public sealed class MISReportStreamDto(DbDataReader reader,string fileName) : IReportStreamDto
    {
        public DbDataReader Reader => reader;

        public string FileName => fileName;

        public ValueTask DisposeAsync() =>
            reader.DisposeAsync();
    }
}
