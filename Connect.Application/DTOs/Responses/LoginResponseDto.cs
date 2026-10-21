namespace Connect.Application.DTOs.Responses
{
    public class LoginResponseDto
    {
      
        public int? UserId { get; set; }
        public string? UserRole { get; set; }
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;

        public string TokenType { get; set; } = "Bearer";
        public DateTime AccessTokenExpiresAtUtc { get; set; }
        public DateTime RefreshTokenExpiresAtUtc { get; set; }
    }
}
