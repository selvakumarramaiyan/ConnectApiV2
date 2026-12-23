namespace Connect.Application.DTOs.Responses.LearnHub;

public sealed class TechnicalSkillsCourseDetailsResponseDto
{
    public int VId { get; set; }

    public string Training { get; set; } = string.Empty;

    public int? ProcessId { get; set; }

    public string ProcessName { get; set; } = string.Empty;

    public int? ModuleVId { get; set; }

    public string ModuleName { get; set; } = string.Empty;

    public int? SubmoduleVId { get; set; }

    public string SubmoduleName { get; set; } = string.Empty;

    public string? VideoId { get; set; }

    public string? Description { get; set; }

    public int OrderId { get; set; }

    public int Active { get; set; }
}