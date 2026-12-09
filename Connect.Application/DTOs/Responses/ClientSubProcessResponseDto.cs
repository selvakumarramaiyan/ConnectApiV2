using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ClientSubProcessSaveResponseDto
    {
        public int CompiledId { get; set; }
        public bool IsCreated { get; set; }
    }

    public class ClientSubProcessDeleteResponseDto
    {
        public int CompiledId { get; set; }
    }

    public class ClientSubProcessResponseDto
    {
        public int CompiledId { get; set; }
        public int? ClientId { get; set; }
        public string? ClientName { get; set; }
        public int? ParentId { get; set; }
        public string? Process { get; set; }
        public string? SubProcess { get; set; }
        public int? Active { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? EffDate { get; set; }
        public int? SubprocessCreatedBy { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? SubprocessCreatedDate { get; set; }
        public int? SubprocessUpdatedBy { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? SubprocessUpdatedDate { get; set; }
    }
}
