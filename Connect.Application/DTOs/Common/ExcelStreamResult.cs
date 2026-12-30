using Connect.Application.Common.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Net.Http.Headers;
namespace Connect.Application.DTOs.Common
{
    public sealed class ExcelStreamResult(IReportStreamDto source) : IActionResult
    {
        public async Task ExecuteResultAsync(ActionContext context)
        {
            var response = context.HttpContext.Response;
            var ct = context.HttpContext.RequestAborted;

            response.ContentType =
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var fileName = source.FileName.EndsWith(
                ".xlsx", StringComparison.OrdinalIgnoreCase)
                ? source.FileName
                : $"{source.FileName}.xlsx";

            response.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment")
                {
                    FileName = fileName
                }.ToString();

            await using (source)
            {
                var dataTable = new DataTable();

                await using (var reader = source.Reader)
                {
                    dataTable.Load(reader);
                }

                ct.ThrowIfCancellationRequested();

                var excelBytes = ExcelWriterHelper.WriteExcel(
                    dataTable,
                    sheetName: "Sheet1",
                    includeHeaders: true,
                    autoFitColumns: true);

                await response.Body.WriteAsync(excelBytes, ct);
            }
        }
    }
}
