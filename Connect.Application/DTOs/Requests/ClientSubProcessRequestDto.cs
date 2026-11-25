using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ClientSubProcessRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Sub Process ID.")]
        public int CompiledId { get; set; }        // 0 = create, > 0 = update
        [Required(ErrorMessage = "Client ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Valid Client ID is required.")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Process ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Valid Parent Process is required.")]
        public int ParentId { get; set; }

        [Required(ErrorMessage = "Sub Process is required.")]
        [StringLength(500, ErrorMessage = "Sub Process cannot exceed 500 characters.")]
        public string SubProcess { get; set; } = string.Empty;

        [Required(ErrorMessage = "Active is required.")]
        [Range(0, 1, ErrorMessage = "Active must be 0 or 1.")]
        public int Active { get; set; }

        public DateTime? TermDate { get; set; }

        [Required(ErrorMessage = "Effective date is required.")]
        public DateTime? EffDate { get; set; }

    }

}
