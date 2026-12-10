using Connect.Application.Common.Converters;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ClientActivitySaveResponseDto
    {
        public int Aid { get; set; }
        public int? ActivityId { get; set; }
        public bool IsCreated { get; set; }
    }

    public class ClientActivityDeleteResponseDto
    {
        public int Aid { get; set; }
    }

    public class ClientActivityResponseDto
    {
        public int Aid { get; set; }
        public int? ClientId { get; set; }
        public string? ClientName { get; set; }
        public int? ProcessId { get; set; }
        public string? ProcessName { get; set; }

        public int? SubProcessId { get; set; }
        public string? SubProcessName { get; set; }
        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; }
        public int? Active { get; set; }
        public string? Frequency { get; set; }
        public string? Description { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? EffDate { get; set; }
        public string? SlaTat { get; set; }
        public decimal? SlaAccuracy { get; set; }
        public int? IsStdTime { get; set; }
        public string? StdTime { get; set; }
        public string? Fte { get; set; }
        public int? BulkTime { get; set; }
        public int? AuditBilling { get; set; }
        public string? ClientSpocOne { get; set; }
        public string? ClientSpocTwo { get; set; }
        public string? ClientSpocThree { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? TermDate { get; set; }
        public int? AddedById { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? AddedDate { get; set; }
        public int? UpdatedById { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? UpdatedDate { get; set; }
    }
}
