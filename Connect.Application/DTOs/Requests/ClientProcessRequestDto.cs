using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ClientProcessRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Process ID.")]
        public int CompiledId { get; set; }        // 0 = create, > 0 = update

        [Range(1, int.MaxValue, ErrorMessage = "Valid Client ID is required.")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Process is required.")]
        [StringLength(500, ErrorMessage = "Process cannot exceed 500 characters.")]
        public string Process { get; set; } = string.Empty;

        [Required(ErrorMessage = "EffDate is required.")]
        public DateTime? EffDate { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999.99", ErrorMessage = "FTE must be a positive number.")]
        public decimal? Fte { get; set; }

        public int Active { get; set; } = 1;

        public DateTime? TermDate { get; set; }


    }
}
