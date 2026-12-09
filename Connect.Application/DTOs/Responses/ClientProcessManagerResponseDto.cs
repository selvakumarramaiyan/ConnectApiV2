using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ClientProcessManagerResponseDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string? ClientName { get; set; }
        public int ProcessId { get; set; }
        public string? ProcessName { get; set; }
        public int ManagerUserId { get; set; }
        public string? ManagerName { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public bool Active { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime CreatedOn { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverter))]
        public DateTime? ModifiedOn { get; set; }
    }

    public class ClientProcessManagerSaveResponseDto
    {
        public int Id { get; set; }
        public bool IsCreated { get; set; }
        public bool IsDuplicate { get; set; }
    }

    public class ClientProcessManagerDeleteResponseDto
    {
        public int Id { get; set; }
    }
}
