using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public class ClientSopRequestDto
    {
        public int? ProcessId { get; set; }

        public int? SubProcessId { get; set; }

        public int? ActivityId { get; set; }

        public string? ProcessName { get; set; }

        public string? SubProcessName { get; set; }

        public string? ActivityName { get; set; }

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string? Description { get; set; }

        public DateTime? TermDate { get; set; }

        public int Active { get; set; } = 1;
    }

    public class ClientSopCreateForm : ClientSopRequestDto
    {
        public List<IFormFile> Files { get; set; } = [];
    }
    public class ClientSopUpdateForm : ClientSopRequestDto
    {
        public IFormFile? File { get; set; }
    }
}
