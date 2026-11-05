using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ProcessRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Process ID.")]
        public int Id { get; set; }                 // 0 = add, > 0 = update

        [Required(ErrorMessage = "Process is required.")]
        [StringLength(500, ErrorMessage = "Process cannot exceed 500 characters.")]
        public string ProcessName { get; set; } = string.Empty;

       
    }
}
