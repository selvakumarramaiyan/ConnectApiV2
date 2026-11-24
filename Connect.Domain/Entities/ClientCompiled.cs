using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class ClientCompiled
    {
        public int CompiledId { get; set; }
        public int? ClientId { get; set; }
        public int? Psid { get; set; }
        public string? Process { get; set; }
        public string? SubProcess { get; set; }
        public int? ParentId { get; set; }
        public int? Active { get; set; }
        public int? ProcessCreatedBy { get; set; }
        public DateTime? ProcessCreatedDate { get; set; }
        public int? ProcessUpdatedBy { get; set; }
        public DateTime? ProcessUpdatedDate { get; set; }
        public int? SubprocessCreatedBy { get; set; }
        public DateTime? SubprocessCreatedDate { get; set; }
        public int? SubprocessUpdatedBy { get; set; }
        public DateTime? SubprocessUpdatedDate { get; set; }
        public string? StdTime { get; set; }
        public DateTime? EffDate { get; set; }
        public DateTime? TermDate { get; set; }
        public int? IsStdTime { get; set; }
        public int? IsGoverance { get; set; }
        public int? BulkTime { get; set; }
        public string? ContactName { get; set; }
        public decimal? Fte { get; set; }
        public string? Pa { get; set; }
    }
}
