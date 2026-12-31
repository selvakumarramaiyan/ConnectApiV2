using System.ComponentModel.DataAnnotations;


namespace Connect.Application.DTOs.Requests
{
    public class ClientActivityRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Activity ID.")]
        public int Aid { get; set; } // 0 = create, > 0 = update

        [Required(ErrorMessage = "Process ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Valid Process is required.")]
        public int ProcessId { get; set; }

        [Required(ErrorMessage = "SubProcess ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Valid Sub Process is required.")]
        public int SubProcessId { get; set; }

        [Required(ErrorMessage = "Activity Name is required.")]
        [StringLength(500, ErrorMessage = "Activity Name cannot exceed 500 characters.")]
        public string ActivityName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Frequency is required.")]
        [StringLength(500)]
        public string? Frequency { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Effective date is required.")]
        public DateTime? EffDate { get; set; }

        [Required(ErrorMessage = "SLA Turnaround Time is required.")]
        [StringLength(500)]
        public string? SlaTat { get; set; }

        [Required(ErrorMessage = "SLA Accuracy is required.")]
        [Range(typeof(decimal), "0", "100", ErrorMessage = "SLA Accuracy must be between 0 and 100.")]
        public decimal? SlaAccuracy { get; set; }

        [Range(0, 1)]
        public int IsStdTime { get; set; }

        [StringLength(50)]
        public string? StdTime { get; set; }

        [Required(ErrorMessage = "FTE is required.")]
        [StringLength(500)]
        public string? Fte { get; set; }

        [Range(0, 1)]
        public int BulkTime { get; set; }

        [Range(0, 1)]
        public int AuditBilling { get; set; }

        // Legacy Client SPOC fields
        [StringLength(500)]
        public string? ClientSpocOne { get; set; }

        [StringLength(500)]
        public string? ClientSpocTwo { get; set; }

        [StringLength(500)]
        public string? ClientSpocThree { get; set; }

        // Client contact ID (TBL_Client_Contact.CCID)
        [Required(ErrorMessage = "Client SPOC is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Valid Client SPOC is required.")]
        public int? ClientSpoc { get; set; }

        [Required(ErrorMessage = "Active is required.")]
        [Range(0, 1, ErrorMessage = "Active must be 0 or 1.")]
        public int Active { get; set; }

        public DateTime? TermDate { get; set; }
    }


}
