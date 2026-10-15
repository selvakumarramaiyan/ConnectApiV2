namespace Connect.Application.DTOs.Responses
{
    public class LoginResponseDto
    {
        public int Uid { get; set; }
        public string? UserId { get; set; }
        public string? Username { get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? EmailAddress { get; set; }
        public string? UserRole { get; set; }
        public string? LoginType { get; set; }
    }
}
