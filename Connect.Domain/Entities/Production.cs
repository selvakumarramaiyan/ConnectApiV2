namespace Connect.Domain.Entities
{
    public class Production
    {
        public int ProductionId { get; set; }
        public int? ClientId { get; set; }
        public int? UserId { get; set; }
        public int? PrevProdId { get; set; }

        // Production details
        public DateTime? ReceivedDate { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string? Process { get; set; }
        public string? SubProcess { get; set; }
        public string? ActivityId { get; set; }
        public string? ClientNameEmailSubject { get; set; }
        public int? Count { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? ProcessTime { get; set; }
        public string? Status { get; set; }
        public string? ProcessedBy { get; set; }
        public string? ProcessComments { get; set; }

        // Quality control and audit
        public string? QcStart { get; set; }
        public string? QcEnd { get; set; }
        public string? QcTime { get; set; }
        public string? QcCreatedBy { get; set; }
        public string? IssueDescription { get; set; }
        public DateTime? QcCreatedDate { get; set; }
        public string? AuditError { get; set; }
        public int? AuditErrorCount { get; set; }
        public string? AuditStatus { get; set; }
        public string? AuditPauseComments { get; set; }
        public string? AuditPrevProdId { get; set; }

        // Common fields
        public string? EeName { get; set; }
        public string? Comments { get; set; }
        public bool? Active { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }

        // SPLI-specific fields
        public int? Agency { get; set; }
        public string? Bdm { get; set; }
        public decimal? EstimatedPayroll { get; set; }

        // Additional production fields
        public string? PracticeArea { get; set; }
        public string? Shift { get; set; }

    }
}
