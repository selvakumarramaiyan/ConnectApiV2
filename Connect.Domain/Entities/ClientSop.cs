using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{
    public class ClientSop
    {
        public int SopId { get; set; }

        public int ClientId { get; set; }
        public string? ClientName { get; set; }

        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public int? SubProcessId { get; set; }
        public string? SubProcessName { get; set; }

        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; }

        public string? SopName { get; set; }
        public string? SopPath { get; set; }

        public DateTime? CreatedDate { get; set; }
        public int? CreatedById { get; set; }
        public string? CreatedByName { get; set; }

        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }

        public DateTime? TermDate { get; set; }

        public int Active { get; set; } = 1;
    }
}
