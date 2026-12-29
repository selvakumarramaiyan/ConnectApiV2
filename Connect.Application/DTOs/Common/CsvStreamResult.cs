using Connect.Application.Common.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;

namespace Connect.Application.DTOs.Common
{
    public sealed class CsvStreamResult(IReportStreamDto source) : IActionResult
    {
        public async Task ExecuteResultAsync(ActionContext context)
        {
            var response = context.HttpContext.Response;
            var ct = context.HttpContext.RequestAborted;

            response.ContentType = "text/csv; charset=utf-8";

            response.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment")
                {
                    FileName = source.FileName
                }.ToString();

            await using (source)
            {
                await using var writer = new StreamWriter(
                    response.Body,
                    new UTF8Encoding(true),
                    64 * 1024,
                    leaveOpen: true);

                await CsvWriterHelper.WriteAsync(source.Reader, writer, ct);
            }
        }
    }
}
