namespace Connect.Application.DTOs.Requests.LearnHub
{
    public sealed record SoftSkillsArchiveUploadRequest(Stream Content,
        string OriginalFileName, long Length);
}
