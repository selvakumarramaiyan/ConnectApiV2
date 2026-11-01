using System;
using System.Collections.Generic;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public sealed class UserClientAvailabilityDto
    {
        public string ClientID { get; set; } = string.Empty;

        public string? AvailabilityStatus { get; set; }

        public int? AvailabilityStatusCode { get; set; }
    }
    public sealed class UserClientAssignRequestDto
    {
        public string ClientID { get; set; } = string.Empty;

        public int Active { get; set; } = 1;

        public List<UserClientAvailabilityDto> ClientAvailability { get; set; } = [];
    }

    public sealed class UserClientUpdateRequestDto
    {
        public string ClientID { get; set; } = string.Empty;

        public List<UserClientAvailabilityDto> ClientAvailability { get; set; } = [];
    }
}
