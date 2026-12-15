using Connect.Application.Common.Converters;
using System.Text.Json.Serialization;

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
        public string? superManagerName { get; set; }
        public string? reportingManagerName { get; set; }
        public string? superManagerId { get; set; }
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
        public string? RoleName { get; set; }
        public bool? IsMFA { get; set; }
        public bool? TextNotify { get; set; }
        public bool? EmailNotify { get; set; }
        public DateTime? PwdModifiedOn { get; set; }
        public string? ClientIDs { get; set; }


    }
    public sealed class UserSavedDto
    {
        public int UserId { get; set; }
        public bool WelcomeEmailSent { get; set; }
        public bool ClientsAssigned { get; set; }
        public string? ClientAssignError { get; set; }
    }


    public sealed class UserLookupDto
    {
        public int UserId { get; set; }
        public string? FullName { get; set; }     // First_Name + ' ' + Last_Name (the SQL alias was "Username")
    }

    public class UserPhotoDto
    {
        public byte[]? Content { get; set; } = [];
        public string ContentType { get; set; } = "application/octet-stream";
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string? Title { get; set; }
        public string? Email { get; set; }
    }
    public class UserDropdownResponseDto
    {
        public int User_ID { get; set; }
        public string? Username { get; set; }
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}
