using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{

    public class UserClientAssignResponseDto
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? ClientId { get; set; }                   // raw CSV as stored
        public bool Active { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<ClientInfoDto> Clients { get; set; } = [];
    }
    public class ClientInfoDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class UserClientAssignSaveResponseDto
    {
        public int Id { get; set; }
        public bool IsCreated { get; set; }
        public bool IsDuplicate { get; set; }
    }

    public class UserClientAssignDeleteResponseDto
    {
        public int Id { get; set; }
    }
}
