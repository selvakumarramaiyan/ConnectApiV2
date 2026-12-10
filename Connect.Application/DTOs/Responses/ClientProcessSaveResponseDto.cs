using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ClientProcessSaveResponseDto
    {
        public int CompiledId { get; set; }
        public int? Psid { get; set; }
        public bool IsCreated { get; set; }
    }

    public class ClientProcessDeleteResponseDto
    {
        public int CompiledId { get; set; }
    }

    public class ClientProcessResponseDto
    {
        public int CompiledId { get; set; }
        public int? ClientId { get; set; }
        public string? ClientName { get; set; }
        public int? Psid { get; set; }
        public string? Process { get; set; }
        public int? Active { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? EffDate { get; set; }
        public decimal? Fte { get; set; }
        public int? ProcessCreatedBy { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? ProcessCreatedDate { get; set; }
        public int? ProcessUpdatedBy { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? ProcessUpdatedDate { get; set; }
    }
}
