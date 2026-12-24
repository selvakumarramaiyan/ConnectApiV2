namespace Connect.Application.DTOs.Responses
{
    public sealed class EOBDailyReportResponseDto
    {
        public List<EOBProductionDetailsDto> ProductionDetails { get; set; } = [];

        public List<EOBProductionSummaryDto> ProductionSummary { get; set; } = [];

        public List<EOBAuditDetailsDto> QCAuditDetails { get; set; } = [];

        public List<EOBAuditSummaryDto> QCAuditSummary { get; set; } = [];

        public List<EOBClientWiseTotalTimeDto> ClientWiseTotalTime { get; set; } = [];

        public List<EOBProcessWiseCountDto> ProcessWiseCount { get; set; } = [];

        public EOBOverallSummaryDto? OverallSummary { get; set; }
    }

    public sealed class EOBProductionDetailsDto
    {
        public long SNo { get; set; }

        public long ProductionID { get; set; }

        public DateTime? Processed_date { get; set; }

        public int Client_ID { get; set; }

        public string? ClientName { get; set; }

        public int? ProcessID { get; set; }

        public string? ProcessName { get; set; }

        public int? SubProcessID { get; set; }

        public string? SubProcessName { get; set; }

        public int? Activity_ID { get; set; }

        public string? ActivityName { get; set; }

        public string? BDM_Name { get; set; }

        public string? Agency { get; set; }

        public decimal? Estimated_Payroll { get; set; }

        public string? EE_Name { get; set; }

        public string? Client_Name_Email_Subject { get; set; }

        public int? Count { get; set; }

        public string? Internal_Error { get; set; }

        public string? Start_Time { get; set; }

        public string? End_Time { get; set; }

        public string? Process_time { get; set; }

        public long ProcessDurationSeconds { get; set; }

        public string? Process_Comments { get; set; }

        public string? Issue_Description { get; set; }

        public int? Processed_By { get; set; }
    }


    public sealed class EOBProductionSummaryDto
    {
        public int Client_ID { get; set; }

        public string? ClientName { get; set; }

        public int TotalRecords { get; set; }

        public long TotalCount { get; set; }

        public decimal TotalInternalError { get; set; }

        public long TotalProductionSeconds { get; set; }

        public string? TotalProductionTime { get; set; }
    }
    public sealed class EOBAuditDetailsDto
    {
        public long SNo { get; set; }

        public long ProductionID { get; set; }

        public DateTime? QC_Createddate { get; set; }

        public int Client_ID { get; set; }

        public string? ClientName { get; set; }

        public int? ProcessID { get; set; }

        public string? ProcessName { get; set; }

        public int? SubProcessID { get; set; }

        public string? SubProcessName { get; set; }

        public int? Activity_ID { get; set; }

        public string? ActivityName { get; set; }

        public string? BDM_Name { get; set; }

        public string? Agency { get; set; }

        public decimal? Estimated_Payroll { get; set; }

        public string? EE_Name { get; set; }

        public string? Client_Name_Email_Subject { get; set; }

        public int? Count { get; set; }

        public string? Internal_Error { get; set; }

        public int? QC_Createdby { get; set; }

        public string? QC_Start { get; set; }

        public string? QC_End { get; set; }

        public string? QC_Time { get; set; }

        public long QCDurationSeconds { get; set; }

        public bool IsBreak { get; set; }

        public DateTime? QC_date { get; set; }
    }
    public sealed class EOBAuditSummaryDto
    {
        public int Client_ID { get; set; }

        public string? ClientName { get; set; }

        public int TotalRecords { get; set; }

        public long TotalCount { get; set; }

        public decimal TotalInternalError { get; set; }

        public long TotalQCDurationSeconds { get; set; }

        public long QCBreakSeconds { get; set; }

        public long AuditSeconds { get; set; }
    }

    public sealed class EOBClientWiseTotalTimeDto
    {
        public int ClientID { get; set; }

        public string? ClientName { get; set; }

        public long ProductionSeconds { get; set; }

        public long QCSeconds { get; set; }

        public long TotalSeconds { get; set; }

        public string? TotalTime { get; set; }
    }
    public sealed class EOBProcessWiseCountDto
    {
        public int? ProcessID { get; set; }

        public string? ProcessName { get; set; }

        public int TotalRecords { get; set; }

        public long TotalCount { get; set; }

        public decimal TotalInternalError { get; set; }
    }
    public sealed class EOBOverallSummaryDto
    {
        public long ProductionSeconds { get; set; }

        public long AuditSeconds { get; set; }

        public long BreakSeconds { get; set; }

        public long TotalSeconds { get; set; }

        public string? ProductionTime { get; set; }

        public string? AuditTime { get; set; }

        public string? BreakTime { get; set; }

        public string? TotalTime { get; set; }
    }
}
