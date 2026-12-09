using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{

    public class ClientMsaSaveResponseDto
    {
        public List<int> MsaIds { get; set; } = [];
        public bool IsCreated { get; set; }
    }

    public class ClientMsaDeleteResponseDto
    {
        public int MsaId { get; set; }
    }

    public class ClientMsaResponseDto
    {
        public int MsaId { get; set; }
        public int? ClientId { get; set; }
        public string? ClientName { get; set; }
        public string? MsaName { get; set; }
        public string? MsaPath { get; set; }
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
