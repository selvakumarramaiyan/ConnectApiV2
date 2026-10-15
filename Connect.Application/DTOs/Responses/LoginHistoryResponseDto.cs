namespace Connect.Application.DTOs.Responses
{
    public class LoginHistoryResponseDto
    {
        public int Lid { get; set; }
        public int? Userid { get; set; }
        public string? Username { get; set; }
        public DateTime? LoginDate { get; set; }
        public string? IpAddress { get; set; }
        public string? MachineName { get; set; }
        public string? Status { get; set; }
        public string? Reason { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? Pincode { get; set; }
        public string? Country { get; set; }
        public int? Active { get; set; }
    }
}
