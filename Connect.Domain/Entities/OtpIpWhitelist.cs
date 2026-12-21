namespace Connect.Domain.Entities
{
    public class OtpIpWhitelist
    {
        public int Id { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool Active { get; set; }
    }
}
