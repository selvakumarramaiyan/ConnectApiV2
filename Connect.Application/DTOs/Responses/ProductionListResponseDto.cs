
namespace Connect.Application.DTOs.Responses
{
    public sealed class ProductionListResponseDto 
    {
        public int ProductionId { get; set; }
        public int? ClientId { get; set; }
        public string? ClientMasterName { get; set; }
        public int? UserId { get; set; }

        // Production Details
        public DateTime? ReceivedDate { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string? Process { get; set; }
        public string? ProcessName { get; set; }
        public string? SubProcess { get; set; }
        public string? SubProcessName { get; set; }
        public string? ActivityId { get; set; }
        public string? ActivityName { get; set; }
        public string? ClientName { get; set; }
        public string? Reference { get; set; }
        public int? Count { get; set; }
        public string? ProcessTime { get; set; }
        public string? ProcessedBy { get; set; }
        public string? ProcessedByName { get; set; }
        public string? Status { get; set; }
        public string? PauseComments { get; set; }

        // SPLI Details
        public string? TaskType { get; set; }
        public string? Bdm { get; set; }
        public string? BdmName { get; set; }
        public decimal? EstimatedPayroll { get; set; }
        public int? AgencyId { get; set; }
        public string? AgencyName { get; set; }

        // Audit Details
        public DateTime? AuditDate { get; set; }
        public string? AuditTime { get; set; }
        public string? AuditBy { get; set; }
        public string? AuditByName { get; set; }
        public string? AuditStatus { get; set; }
        public string? AuditPauseComments { get; set; }

        // Action permissions
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanAudit { get; set; }
        public bool CanAssign { get; set; }
        public bool CanResume { get; set; }

    }
}
