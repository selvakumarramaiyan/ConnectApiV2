using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class ActivityMaster
    {
        public int AId { get; set; }
        public int? CID { get; set; }
        public int? PID { get; set; }
        public int? SPID { get; set; }
        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; }
        public int? Active { get; set; }
        public int? AddedById { get; set; }
        public DateTime? AddedDate { get; set; }
        public int? UpdatedById { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? Frequency { get; set; }
        public string? Description { get; set; }
        public DateTime? Eff_Date { get; set; }
        public string? SLA_TAT { get; set; }
        public decimal? SLA_Accuracy { get; set; }
        public int? IsStdTime { get; set; }
        public string? Std_Time { get; set; }
        public string? FTE { get; set; }
        public int? BulkTime { get; set; }
        public int? Audit_Billing { get; set; }
        public string? ClientSPOC_One { get; set; }
        public string? ClientSPOC_Two { get; set; }
        public string? ClientSPOC_Three { get; set; }
        public DateTime? TermDate { get; set; }
    }
}
