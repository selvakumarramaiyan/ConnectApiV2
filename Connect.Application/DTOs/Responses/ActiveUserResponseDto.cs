namespace Connect.Application.DTOs.Responses
{
    public class ActiveUserResponseDto
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Title { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? ReportingManager { get; set; }
        public string? IsManager { get; set; }
        public int? RoleId { get; set; }
        public bool? Active { get; set; }
        public string? Location { get; set; }
        public DateTime? DOJ { get; set; }
        public string? ShiftType { get; set; }
        public string? Entity { get; set; }
        public string? RoleName { get; set; }
    }
}
