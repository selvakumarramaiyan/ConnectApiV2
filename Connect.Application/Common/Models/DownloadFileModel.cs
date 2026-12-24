namespace Connect.Application.Common.Models
{
    public sealed record DownloadFileModel(
        byte[] Content,
        string FileName,
        string ContentType);
}
