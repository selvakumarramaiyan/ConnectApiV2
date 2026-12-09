using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ClientContactResponseDto
    {
        public int Ccid { get; set; }
        public int ClientId { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public string? Designation { get; set; }
        public string? Code { get; set; }
        public string? ContactNumber { get; set; }
        public string? Extension { get; set; }
        public string? EmailId { get; set; }
        public int Active { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime CreatedDate { get; set; }
        public int CreatedById { get; set; }
        public string? CreatedByName { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }
    }

    public class ClientContactSaveResponseDto
    {
        public int Ccid { get; set; }
        public bool IsCreated { get; set; }
    }

    public class ClientContactDeleteResponseDto
    {
        public int Ccid { get; set; }
    }
}
