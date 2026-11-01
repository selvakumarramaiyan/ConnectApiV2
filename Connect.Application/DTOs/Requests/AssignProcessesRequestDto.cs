using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{

    public class AssignProcessRequestDto
    {
        [Required] public int UserId { get; set; }
        [Required] public int ClientId { get; set; }                      // ddlClient value
        [Required] public string ClientName { get; set; } = string.Empty; // ddlClient text

        [Required, MinLength(1, ErrorMessage = "Please select at least one process.")]
        public List<string> Processes { get; set; } = new();              // chkProcessGroup
    }


    public class UpdateProcessRequestDto
    {
        [Required] public string UserId { get; set; } = string.Empty;
        [Required] public int ClientId { get; set; }

        [Required, MinLength(1, ErrorMessage = "Please select at least one process.")]
        public List<string> Processes { get; set; } = new();
    }

   
}
