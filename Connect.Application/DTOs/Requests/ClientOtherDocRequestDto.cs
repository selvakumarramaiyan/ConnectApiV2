using Connect.Application.Common.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ClientOtherDocRequestDto
    {


        [Range(1, int.MaxValue, ErrorMessage = "Valid Client ID is required.")]
        public int ClientId { get; set; }

        public DateTime? TermDate { get; set; }

    }
    public class ClientOtherDocCreateForm : ClientOtherDocRequestDto
    {
        [PdfFiles]
        public List<IFormFile> Files { get; set; } = [];
    }

    public class ClientOtherDocUpdateForm : ClientOtherDocRequestDto
    {
        [PdfFiles(Required = false)]
        public IFormFile? File { get; set; }          // optional: replaces the stored file
    }
}
