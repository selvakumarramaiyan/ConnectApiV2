using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{

    public class ClientSowSaveResponseDto
    {
        public List<int> SowIds { get; set; } = [];
        public bool IsCreated { get; set; }
    }

    public class ClientSowDeleteResponseDto
    {
        public int SowId { get; set; }
    }

    public class ClientSowResponseDto
    {
        public int SowId { get; set; }
        public int? ClientId { get; set; }
        public string? ClientName { get; set; }
        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }
        public string? Fte { get; set; }
        public string? Hrly { get; set; }
        public string? FlatFee { get; set; }
        public string? SowName { get; set; }
        public string? SowPath { get; set; }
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
        public int? Active { get; set; }
    }
}
