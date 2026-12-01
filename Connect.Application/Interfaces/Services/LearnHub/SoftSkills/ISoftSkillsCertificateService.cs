namespace Connect.Application.Interfaces.Services.LearnHub.SoftSkills
{
    public interface ISoftSkillsCertificateService
    {
        byte[] Generate(string employeeName, DateTime completionDate);
    }
}
