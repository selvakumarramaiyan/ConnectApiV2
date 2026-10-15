using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public class ActivitySaveRequestDto
    {
        public int AId { get; set; }
        public int? CID { get; set; }
        public int? PID { get; set; }
        public int? SPID { get; set; }
        public int? ActivityId { get; set; }

        [Required]
        public string ActivityName { get; set; } = string.Empty;
        public int? Active { get; set; }
        public int? AddedById { get; set; }
        public int? UpdatedById { get; set; }

        [MaxLength(500)]
        public string? Frequency { get; set; }
        public string? Description { get; set; }
        public DateTime? EffDate { get; set; }

        [MaxLength(500)]
        public string? SLATAT { get; set; }
        public decimal? SLAAccuracy { get; set; }
        public int? IsStdTime { get; set; }

        [MaxLength(50)]
        public string? StdTime { get; set; }

        [MaxLength(500)]
        public string? FTE { get; set; }
        public int? BulkTime { get; set; }
        public int? AuditBilling { get; set; }

        [MaxLength(500)]
        public string? ClientSPOCOne { get; set; }

        [MaxLength(500)]
        public string? ClientSPOCTwo { get; set; }

        [MaxLength(500)]
        public string? ClientSPOCThree { get; set; }
        public DateTime? TermDate { get; set; }
    }
}
