using Connect.Application.Common.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ClientSowRequestDto
    {

        [Range(1, int.MaxValue, ErrorMessage = "Valid Client ID is required.")]
        public int ClientId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Valid Process is required.")]
        public int ProcessId { get; set; }          // CompiledID of the process

        [StringLength(100)] public string? Fte { get; set; }
        [StringLength(100)] public string? Hrly { get; set; }
        [StringLength(100)] public string? FlatFee { get; set; }
        public DateTime? TermDate { get; set; }

    }
    

    // Inherit the annotated DTO so the metadata rules are reused.
    public class ClientSowCreateForm : ClientSowRequestDto
    {
        [PdfFiles]
        public List<IFormFile> Files { get; set; } = [];
    }

    public class ClientSowUpdateForm : ClientSowRequestDto
    {
        [PdfFiles(Required = false)]
        public IFormFile? File { get; set; }          // optional: replaces the stored PDF
    }

 
}
