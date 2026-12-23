using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests.LearnHub;

public sealed class TechnicalSkillsCourseGridRequestDto
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 200)]
    public int PageSize { get; set; } = 50;

    [StringLength(200)]
    public string? Search { get; set; }

    [StringLength(40)]
    public string? SortBy { get; set; } = "OrderId";

    [StringLength(8)]
    public string? SortDirection { get; set; } = "ASC";

    public bool? Active { get; set; }

    [Range(0, 2)]
    public int? CourseStatus { get; set; }

    [Range(1, int.MaxValue)]
    public int? ProcessId { get; set; }

    [Range(1, int.MaxValue)]
    public int? ModuleVId { get; set; }

    [Range(1, int.MaxValue)]
    public int? SubmoduleVId { get; set; }
}
