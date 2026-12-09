
using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class CAPALogResponseDto
    {
        public long CAPAID { get; set; }
        public long? ReferenceID { get; set; }

        public string? IssueType { get; set; }
        public string? ErrorCategory { get; set; }
        public string? ErrorSubCategory { get; set; }
        public int? NoOfErrors { get; set; }

        public int? ClientId { get; set; }
        public string? ClientName { get; set; }

        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public int? SubProcessId { get; set; }
        public string? SubProcessName { get; set; }

        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; }

        public string? TaskType { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? IssueDate { get; set; }
        public string? IssueDescription { get; set; }
        public string? RootCause { get; set; }
        public string? CorrectiveAction { get; set; }
        public string? PreventiveAction { get; set; }
        public string? Comments { get; set; }

        public string? Criticality { get; set; }
        public string? FrequencyOfIssue { get; set; }

        public string? ReportedBy { get; set; }

        public int? ProcessorId { get; set; }
        public string? ProcessorName { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? IssueCorrectedDate { get; set; }

        public int? EmployeesAffected { get; set; }

        public string? Status { get; set; }

        public int? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? CreatedDate { get; set; }

        public int? ModifiedBy { get; set; }
        public string? ModifiedByName { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? ModifiedDate { get; set; }
    }


    public class CAPASaveResponseDto
    {
        public long CAPAID { get; set; }
        public bool IsCreated { get; set; }
    }

    public class CAPAErrorMasterResponseDto
    {
        public int ErrorId { get; set; }

        public string ErrorName { get; set; } = string.Empty;

        public int? ParentErrorId { get; set; }

        public string? ParentErrorName { get; set; }

        public int SortOrder { get; set; }

        public bool Active { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime CreatedDate { get; set; }
    }

}
