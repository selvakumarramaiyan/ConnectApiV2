using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ClientSopRequestDto
    {
        [Range(1, int.MaxValue)]
        public int ClientId { get; set; }

        public int? ProcessId { get; set; }

        public int? SubProcessId { get; set; }

        public int? ActivityId { get; set; }

        public string? ProcessName { get; set; }

        public string? SubProcessName { get; set; }

        public string? ActivityName { get; set; }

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
