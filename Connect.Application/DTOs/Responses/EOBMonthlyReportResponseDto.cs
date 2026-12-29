namespace Connect.Application.DTOs.Responses
{
    public sealed class EOBMonthlyReportResponseDto
    {
        public EOBMonthlyReportHeaderDto? ReportHeader { get; set; }

        public List<EOBMonthlyProductionDetailsDto> ProductionDetails { get; set; } = [];

        public List<EOBMonthlyProductionDetailsDto> QCAuditDetails { get; set; } = [];

        public List<EOBMonthlyProcessWiseCountDto> ProcessWiseCount { get; set; } = [];

        public List<EOBMonthlyClientWiseTotalTimeDto> ClientWiseTotalTime { get; set; } = [];

        public EOBMonthlyOverallSummaryDto? OverallSummary { get; set; }
    }

    public sealed class EOBMonthlyReportHeaderDto
    {
        public string? ReportTitle { get; set; }
        public string? ProcessorName { get; set; }
        public string? EmpID { get; set; }
        public string? MonthName { get; set; }
        public int ReportYear { get; set; }
    }

    public sealed class EOBMonthlyProductionDetailsDto
    {
        public long SNo { get; set; }
        public long ProductionID { get; set; }
        public DateTime? Date { get; set; }
        public int Client_ID { get; set; }
        public string? Project { get; set; }

        public string? Process { get; set; }
        public string? SubProcess { get; set; }

        public string? BDM_Name { get; set; }
        public string? Agency { get; set; }
        public decimal? Estimated_Payroll { get; set; }

        public string? ClientName { get; set; }
        public int? Count { get; set; }

        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? Duration { get; set; }
        public string? Comments { get; set; }

        public long DurationSeconds { get; set; }
        public bool IsBreak { get; set; }
    }

    public sealed class EOBMonthlyProcessWiseCountDto
    {
        public string? Process { get; set; }
        public long TotalCount { get; set; }
    }

    public sealed class EOBMonthlyClientWiseTotalTimeDto
    {
        public int Client_ID { get; set; }
        public string? Project { get; set; }
        public long TotalSeconds { get; set; }
        public string? TotalTime { get; set; }
    }

    public sealed class EOBMonthlyOverallSummaryDto
    {
        public long ProductionSeconds { get; set; }
        public long BreakSeconds { get; set; }
        public long AuditSeconds { get; set; }
        public long TotalSeconds { get; set; }
        public string? ProductionTime { get; set; }
        public string? BreakTime { get; set; }
        public string? AuditTime { get; set; }
        public string? TotalTime { get; set; }
        public long AuditCount { get; set; }
    }
}
