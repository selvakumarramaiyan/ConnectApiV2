namespace Connect.Application.DTOs.Responses;

public sealed class AssignProductionResponseDto
{
    public int OriginalProductionId { get; set; }
    public int NewProductionId { get; set; }
    public string AssignmentType { get; set; } = string.Empty;
}
