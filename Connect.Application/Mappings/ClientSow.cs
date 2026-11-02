using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.Mappings
{
    public class ClientSow
    {
        public int SowId { get; set; }
        public int? ClientId { get; set; }          // CID
        public string? ClientName { get; set; }     // Client
        public int? ProcessId { get; set; }         // PID (process CompiledID)
        public string? ProcessName { get; set; }    // Process
        public string? Fte { get; set; }
        public string? Hrly { get; set; }
        public string? FlatFee { get; set; }
        public string? SowName { get; set; }        // SOW (original file name)
        public string? SowPath { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? CreatedById { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? TermDate { get; set; }
        public int? Active { get; set; }
    }
}
