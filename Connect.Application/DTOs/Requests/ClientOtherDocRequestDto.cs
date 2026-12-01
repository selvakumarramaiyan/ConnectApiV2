using Connect.Application.Common.Models;
using Microsoft.AspNetCore.Http;


namespace Connect.Application.DTOs.Requests
{
    public class ClientOtherDocRequestDto
    {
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
