namespace Connect.Application.DTOs.Requests.LearnHub.SoftSkills
{
    public sealed record SoftSkillsArchiveUploadRequest(Stream Content,
        string OriginalFileName, long Length);
}
