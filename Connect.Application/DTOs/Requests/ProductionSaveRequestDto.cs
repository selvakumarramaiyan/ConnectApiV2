namespace Connect.Application.DTOs.Requests
{
    public sealed class ProductionSaveRequestDto
    {
        public ProductionFieldsRequestDto? Production { get; set; }
        public ProductionAuditRequestDto? Audit { get; set; }
    }

    public sealed class ProductionFieldsRequestDto
    {
        public int? ClientId { get; set; }
        public DateTime? ReceivedDate { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string? Process { get; set; }
        public string? SubProcess { get; set; }
        public string? ActivityId { get; set; }
        public string? ClientName { get; set; }
        public string? Reference { get; set; }
        public int? Count { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? ProcessTime { get; set; }
        public string? Status { get; set; }
        public string? ProcessComments { get; set; }
        public string? PauseComments { get; set; }
        public int? ProcessedById { get; set; }

        // SPLI
        public int? AgencyId { get; set; }
        public string? Bdm { get; set; }
        public decimal? EstimatedPayroll { get; set; }
    }

    public sealed class ProductionAuditRequestDto
    {
        public string? AuditError { get; set; }
        public int? AuditErrorCount { get; set; }
        public string? IssueDescription { get; set; }
        public string? AuditStatus { get; set; }
        public string? QcStart { get; set; }
        public string? QcEnd { get; set; }
        public string? QcTime { get; set; }
        public string? AuditPauseComments { get; set; }
        public int? AuditedById { get; set; }
        public DateTime? QC_Createddate { get; set; }
    }

    public sealed class ProductionPauseRequestDto
    {
        public string? EndTime { get; set; }
        public string? ProcessTime { get; set; }
        public string? Status { get; set; }
        public string? ProcessComments { get; set; }
        public string? PauseComments { get; set; }
        public int ProcessedById { get; set; }
        public DateTime? ProcessedDate { get; set; }
    }

    public sealed class AuditPauseRequestDto
    {
        public string? QcEnd { get; set; }
        public string? QcTime { get; set; }
        public string? IssueDescription { get; set; }
        public string? AuditError { get; set; }
        public int? AuditErrorCount { get; set; }
        public string? AuditStatus { get; set; }
        public string? AuditPauseComments { get; set; }
        public int AuditedById { get; set; }
        public DateTime? QC_Createddate { get; set; }
    }

    public sealed class ProductionEditRequestDto
    {
        public DateTime? ReceivedDate { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string? Process { get; set; }
        public string? SubProcess { get; set; }
        public string? ActivityId { get; set; }
        public string? ClientName { get; set; }
        public string? Reference { get; set; }
        public int? Count { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? ProcessTime { get; set; }
        public string? Status { get; set; }
        public string? ProcessComments { get; set; }
        public int? ProcessedById { get; set; }

        // SPLI
        public int? AgencyId { get; set; }
        public string? Bdm { get; set; }
        public decimal? EstimatedPayroll { get; set; }
    }

    public sealed class ProductionAuditEditRequestDto
    {
        public string? AuditError { get; set; }
        public int? AuditErrorCount { get; set; }
        public string? IssueDescription { get; set; }
        public string? AuditStatus { get; set; }
        public string? QcStart { get; set; }
        public string? QcEnd { get; set; }
        public string? QcTime { get; set; }
        public int? AuditedById { get; set; }
        public DateTime? QC_Createddate { get; set; }
    }
}
