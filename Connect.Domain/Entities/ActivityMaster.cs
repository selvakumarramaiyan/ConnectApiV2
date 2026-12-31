namespace Connect.Domain.Entities
{
    public class ActivityMaster
    {
        public int Aid { get; set; }
        public int? ClientId { get; set; }          // CID
        public int? ProcessId { get; set; }         // PID
        public int? SubProcessId { get; set; }      // SPID
        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; }
        public int? Active { get; set; }
        public int? AddedById { get; set; }
        public DateTime? AddedDate { get; set; }
        public int? UpdatedById { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? Frequency { get; set; }
        public string? Description { get; set; }
        public DateTime? EffDate { get; set; }
        public string? SlaTat { get; set; }
        public decimal? SlaAccuracy { get; set; }
        public int? IsStdTime { get; set; }
        public string? StdTime { get; set; }
        public string? Fte { get; set; }            // VARCHAR(500) in the table
        public int? BulkTime { get; set; }
        public int? AuditBilling { get; set; }
        public string? ClientSpocOne { get; set; }
        public string? ClientSpocTwo { get; set; }
        public string? ClientSpocThree { get; set; }
        public DateTime? TermDate { get; set; }
        public int? ClientSpoc { get; set; }        // TBL_Client_Contact.CCID
    }
}
