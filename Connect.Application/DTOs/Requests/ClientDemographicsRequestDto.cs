using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public class ClientDemographicsRequestDto
    {
        public int ClientId { get; set; }
        [Required]
        public string ClientName { get; set; } = string.Empty;
        public string? Industry { get; set; }
        [Required]
        public string Address { get; set; } = string.Empty;
        [Required]
        public string City { get; set; } = string.Empty;
        [Required]
        public string State { get; set; } = string.Empty;
        [Required]
        public string Zip { get; set; } = string.Empty;
        public string? PhoneNo { get; set; }
        public string? Logos { get; set; }
        public int? Status { get; set; }
        [Required]
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Active { get; set; } = 1;
        [Required]
        public string TypeOfClient { get; set; } = string.Empty;
        [Range(1, int.MaxValue)]
        public int UserId { get; set; }
    }
}
