using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{

    public class CAPALogRequestDto
    {
        public long CAPAID { get; set; }
        public long? ReferenceID { get; set; }

        [Required(ErrorMessage = "Issue Type is required.")]
        public string IssueType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Error Category is required.")]
        public string ErrorCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "Error Sub Category is required.")]
        public string ErrorSubCategory { get; set; } = string.Empty;

        [Required(ErrorMessage = "Number of Errors is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Number of Errors must be greater than zero.")]
        public int NoOfErrors { get; set; }

        [Required(ErrorMessage = "Client is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Client.")]
        public int ClientId { get; set; }

        public string ClientName { get; set; } = string.Empty;

        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public int? SubProcessId { get; set; }
        public string? SubProcessName { get; set; }

        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; }
        public string? TaskType { get; set; }

        [Required(ErrorMessage = "Issue Date is required.")]
        public DateTime IssueDate { get; set; }

        public string? IssueDescription { get; set; }
        public string? RootCause { get; set; }
        public string? CorrectiveAction { get; set; }
        public string? PreventiveAction { get; set; }
        public string? Comments { get; set; }

        public string Criticality { get; set; } = string.Empty;
        public string? FrequencyOfIssue { get; set; }

        [Required(ErrorMessage = "Reported By is required.")]
        public string ReportedBy { get; set; } = string.Empty;

        [Required(ErrorMessage = "Processor is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid Processor.")]
        public int ProcessorId { get; set; }

        public string? ProcessorName { get; set; }

        public DateTime? IssueCorrectedDate { get; set; }
        public int? EmployeesAffected { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; } = string.Empty;
    }

    public class CAPAErrorMasterRequestDto
    {
        public int ErrorId { get; set; }

        public string ErrorName { get; set; } = string.Empty;

        public int? ParentErrorId { get; set; }

        public int SortOrder { get; set; }

        public bool Active { get; set; } = true;
    }

}
