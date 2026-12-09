using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{

    public class ClientOtherDocSaveResponseDto
    {
        public List<int> OdsIds { get; set; } = [];
        public bool IsCreated { get; set; }
    }

    public class ClientOtherDocDeleteResponseDto
    {
        public int OdsId { get; set; }
    }

    public class ClientOtherDocResponseDto
    {
        public int OdsId { get; set; }
        public int? ClientId { get; set; }
        public string? ClientName { get; set; }
        public string? OtherDocsName { get; set; }
        public string? OtherDocsPath { get; set; }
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
