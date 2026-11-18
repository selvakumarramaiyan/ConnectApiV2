using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Domain.Entities
{

    public class CAPALog
    {
        public long CAPAID { get; set; }
        public long? ReferenceID { get; set; }

        public string IssueType { get; set; } = string.Empty;
        public string? ErrorCategory { get; set; }
        public string? ErrorSubCategory { get; set; }
        public int NoOfErrors { get; set; }

        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;

        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public int? SubProcessId { get; set; }
        public string? SubProcessName { get; set; }

        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; }

        public DateTime IssueDate { get; set; }
        public string? IssueDescription { get; set; }

        public string? CorrectiveAction { get; set; }
        public string? PreventiveAction { get; set; }
        public string? Comments { get; set; }

        public string? Criticality { get; set; }
        public string? FrequencyOfIssue { get; set; }

        public string ReportedBy { get; set; } = string.Empty;

        public int ProcessorId { get; set; }
        public string? ProcessorName { get; set; }

        public DateTime? IssueCorrectedDate { get; set; }
        public int? EmployeesAffected { get; set; }

        public string Status { get; set; } = string.Empty;

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }
        public string? ModifiedByName { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public int? DeletedBy { get; set; }
        public string? DeletedByName { get; set; }
        public DateTime? DeletedDate { get; set; }

        public bool Active { get; set; }

        public string? RootCause { get; set; }
        public string? TaskType { get; set; }
    }

}
