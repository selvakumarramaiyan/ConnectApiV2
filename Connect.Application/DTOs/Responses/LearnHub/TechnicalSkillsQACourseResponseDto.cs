namespace Connect.Application.DTOs.Responses.LearnHub;

public sealed class TechnicalSkillsQACourseResponseDto
{
    public int CourseVId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public int? ModuleVId { get; set; }
    public string? ModuleName { get; set; }
    public int? SubmoduleVId { get; set; }
    public string? SubmoduleName { get; set; }
}