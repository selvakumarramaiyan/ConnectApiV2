using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class UserMasterResponseDto
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Title { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? ReportingManager { get; set; }
        public string? IsManager { get; set; }
        public string? NotificationEmail { get; set; }
        public int? RoleId { get; set; }
        public bool? Active { get; set; }
        public string? Location { get; set; }
        public double? PerUnit { get; set; }
        public string? PA { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? DOJ { get; set; }
        public string? ShiftType { get; set; }
        public int? SuperManager { get; set; }
        public bool? IsMIS { get; set; }
        public string? Entity { get; set; }
        public bool? IsSPLI { get; set; }
        public string? RoleName { get; set; }
    }
}
