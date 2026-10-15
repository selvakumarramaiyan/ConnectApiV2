using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public class UserSaveRequestDto
    {
        public int Uid { get; set; }
        public string? UserId { get; set; }
        [Required]
        public string Username { get; set; } = string.Empty;
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? Password { get; set; }
        public string? Title { get; set; }
        public string? EmailAddress { get; set; }
        public string? PhoneNo { get; set; }
        public string? ReportingManager { get; set; }
        public int? IsManager { get; set; }
        public string? Status { get; set; }
        public int? NotiEmail { get; set; }
        public string? UserRole { get; set; }
        public string? PClientAssigned { get; set; }
        public string? PDepartAssigned { get; set; }
        public string? LoginType { get; set; }
        public int? Active { get; set; }
    }
}
