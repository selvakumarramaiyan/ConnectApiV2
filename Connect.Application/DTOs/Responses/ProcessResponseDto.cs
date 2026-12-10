using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ProcessSaveResponseDto
    {
        public int Id { get; set; }
        public bool IsCreated { get; set; }
        public bool IsDuplicate { get; set; }
    }

    public class ProcessDeleteResponseDto
    {
        public int Id { get; set; }
    }

    public class ProcessResponseDto
    {
        public int Id { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public int Active { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
