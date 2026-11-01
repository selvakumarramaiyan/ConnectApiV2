namespace Connect.Application.DTOs.Responses
{
    public class UserResponseDto
    {
        public int User_ID { get; set; }

        public string? Username { get; set; }
        // public string? Password { get; set; }
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Title { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? CountryCode { get; set; }
        public string? Reporting_manager { get; set; }
        public string? Is_Manager { get; set; }
        public string? Notification_Email { get; set; }

        public int? Role_Id { get; set; }
        public bool? Active { get; set; }

        public string? Createdby { get; set; }
        public DateTime? Createddate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? Updateddate { get; set; }

        public bool? Login_Status { get; set; }

        public string? Location { get; set; }
        public double? PerUnit { get; set; }
        public string? PA { get; set; }
        public string? Photo { get; set; }
        public DateTime? DOJ { get; set; }

        public string? ShiftType { get; set; }
        public int? SuperManager { get; set; }
        public bool? IsMIS { get; set; }

        public string? Entity { get; set; }
        public bool? IsSPLI { get; set; }
        public string? RoleName { get; set; }
        public bool? IsMFA { get; set; }

        public bool? TextNotify { get; set; }
        public bool? EmailNotify { get; set; }

        public DateTime? PwdModifiedOn { get; set; }


    }
    public sealed class UserSavedDto
    {
        public int UserId { get; set; }
        public bool WelcomeEmailSent { get; set; }
    }

    public class PagedResponseDto<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling((double)TotalCount / PageSize)
                : 0;
    }
}
