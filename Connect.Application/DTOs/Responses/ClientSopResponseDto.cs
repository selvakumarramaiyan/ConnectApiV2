using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ClientSopResponseDto
    {
        public int SopId { get; set; }

        public int ClientId { get; set; }
        public string? ClientName { get; set; }

        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public int? SubProcessId { get; set; }
        public string? SubProcessName { get; set; }

        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; }

        public string? SopName { get; set; }
        public string? SopPath { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? CreatedDate { get; set; }
        public int? CreatedById { get; set; }
        public string? CreatedByName { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? TermDate { get; set; }

        public int Active { get; set; }
    }
    public class ClientSopSaveResponseDto
    {
        public List<int> SopIds { get; set; } = [];

        public bool IsCreated { get; set; }
    }
    public class ClientSopDeleteResponseDto
    {
        public int SopId { get; set; }
    }
}
