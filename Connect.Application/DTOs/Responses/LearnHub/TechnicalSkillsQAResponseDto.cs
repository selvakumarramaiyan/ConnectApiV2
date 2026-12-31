namespace Connect.Application.DTOs.Responses.LearnHub;

public sealed class TechnicalSkillsQAResponseDto
{
    public int QuestionId { get; set; }
    public int CourseVId { get; set; }
    public string? Question { get; set; }
    public int? TypeId { get; set; }
    public string? Option1 { get; set; }
    public string? Option2 { get; set; }
    public string? Option3 { get; set; }
    public string? Option4 { get; set; }
    public int? CorrectOption { get; set; }
}