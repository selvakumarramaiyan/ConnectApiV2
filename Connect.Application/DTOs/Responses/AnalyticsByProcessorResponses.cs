namespace Connect.Application.DTOs.Responses;

public sealed class AnalyticsByProcessorSummaryItemDto
{
    public int UserID { get; set; }
    public string? Name { get; set; }
    public string? EmployeeID { get; set; }
    public string? PracticeArea { get; set; }
    public string? ShiftType { get; set; }
    public decimal? Tenure { get; set; }
    public string? MonthYear { get; set; }
    public decimal? ProductivityPercent { get; set; }
    public decimal TotalTime { get; set; }
    public decimal OfficeTime { get; set; }
}

public sealed class AnalyticsByProcessorDetailItemDto
{
    public int UID { get; set; }
    public int UserID { get; set; }
    public string? Name { get; set; }
    public string? EmployeeID { get; set; }
    public decimal? Tenure { get; set; }
    public string? ShiftType { get; set; }
    public DateTime? Date { get; set; }
    public decimal? Productivity { get; set; }
    public decimal? TotalTimeHours { get; set; }
    public decimal? OfficeTimeHours { get; set; }
}


