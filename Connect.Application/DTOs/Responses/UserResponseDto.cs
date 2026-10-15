namespace Connect.Application.DTOs.Responses
{
    public class UserResponseDto
    {
        public int Uid { get; set; }
        public string? UserId { get; set; }
        public string? Username { get; set; }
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
