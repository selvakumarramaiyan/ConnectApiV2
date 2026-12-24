namespace Connect.Application.DTOs.Responses;

public sealed class ProcessHierarchyResponseDto
{
    public string? Client_Name { get; set; }
    public int? Process_ID { get; set; }
    public string? Process_Name { get; set; }
    public int? Subprocess_ID { get; set; }
    public string? Subprocess_Name { get; set; }
    public int? Activity_ID { get; set; }
    public string? Activity_Name { get; set; }
}