using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

namespace Connect.Application.DTOs.Responses
{
    public class ClientDemographicsResponseDto
    {
        public int ClientId { get; set; }
        public string? ClientName { get; set; }
        public string? Industry { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Zip { get; set; }
        public string? PhoneNo { get; set; }
        public string? Logos { get; set; }
        public int? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? Active { get; set; }
        public string? TypeOfClient { get; set; }
        public int? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public int? Updatedby { get; set; }
        public DateTime? Updateddate { get; set; }
        public string? FullName { get; set; }

    }

    public class ClientDeleteResponseDto
    {
        public int ClientId { get; set; }
    }
}
