using Connect.Application.Common.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ClientMsaRequestDto
    {
        
        [Range(1, int.MaxValue, ErrorMessage = "Valid Client ID is required.")]
        public int ClientId { get; set; }

        public DateTime? TermDate { get; set; }

      
    }
    public class ClientMsaCreateForm : ClientMsaRequestDto
    {
        [PdfFiles]
        public List<IFormFile> Files { get; set; } = [];
    }

    public class ClientMsaUpdateForm : ClientMsaRequestDto
    {
        [PdfFiles(Required = false)]
        public IFormFile? File { get; set; }          // optional: replaces the stored PDF
    }
}
