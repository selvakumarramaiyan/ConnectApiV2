using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public class ClientDemographicsRequestDto
    {
        [Range(0, int.MaxValue, ErrorMessage = "Invalid Client ID.")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "Please enter the Client Name.")]
        public string ClientName { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Industry cannot exceed 500 characters.")]
        public string? Industry { get; set; }

        [Required(ErrorMessage = "Please enter the Address.")]
        [MaxLength(500, ErrorMessage = "Address cannot exceed 500 characters.")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the City.")]
        [MaxLength(500, ErrorMessage = "City cannot exceed 500 characters.")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the State.")]
        [MaxLength(50, ErrorMessage = "State cannot exceed 50 characters.")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the Zip.")]
        [MaxLength(50, ErrorMessage = "Zip cannot exceed 50 characters.")]
        public string Zip { get; set; } = string.Empty;

        [MaxLength(50, ErrorMessage = "Phone Number cannot exceed 50 characters.")]
        public string? PhoneNo { get; set; }

        [MaxLength(500, ErrorMessage = "Logos cannot exceed 500 characters.")]
        public string? Logos { get; set; }

        [Required(ErrorMessage = "Please select the Effective Date.")]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "Please select the Type of Client.")]
        public string TypeOfClient { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select the Client Status.")]
        [Range(0, 1, ErrorMessage = "Invalid Client Status.")]
        public int Status { get; set; } = 1;

        public DateTime? EndDate { get; set; }
    }
}
