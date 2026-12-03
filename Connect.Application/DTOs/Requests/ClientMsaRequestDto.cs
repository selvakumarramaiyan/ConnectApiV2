using Connect.Application.Common.Models;
using Microsoft.AspNetCore.Http;


namespace Connect.Application.DTOs.Requests
{
    public class ClientMsaRequestDto
    {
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
