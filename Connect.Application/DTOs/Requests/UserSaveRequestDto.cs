using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public abstract class UserSaveRequestDtoBase
    {
        [Required, StringLength(100)] public string FirstName { get; set; } = string.Empty;
        [Required, StringLength(100)] public string LastName { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(150)] public string Email { get; set; } = string.Empty;

        [Required, RegularExpression(@"^\+?\d{1,4}$", ErrorMessage = "Country code is not valid.")]
        public string CountryCode { get; set; } = string.Empty;

        [Required, RegularExpression(@"^\d{7,15}$", ErrorMessage = "Phone must be 7 to 15 digits.")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(100)] public string? Designation { get; set; }          // @Title
        [StringLength(500)] public string? Location { get; set; }
        public int ReportingManagerId { get; set; }                           // 0 = none
        public int SuperManagerId { get; set; }                               // 0 = none
        public int PracticeAreaId { get; set; }                               // @PA, 0 = none
        public DateTime? DateOfJoining { get; set; }                          // @DOJ
        [StringLength(50)] public string? ShiftType { get; set; }             // text, as the old form sent it
        public bool IsManager { get; set; }
        public bool IsMis { get; set; }
        public bool IsSpli { get; set; }

        [RegularExpression("^(CogNet|Insource)$", ErrorMessage = "Entity must be CogNet or Insource.")]
        public string? Entity { get; set; }                                   // null = neither

        [Range(1, int.MaxValue)] public int RoleId { get; set; }
        [Required, StringLength(200)] public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }

    public sealed class CreateUserRequestDto : UserSaveRequestDtoBase
    {
        [Required, StringLength(50)] public string Username { get; set; } = string.Empty;
        [Required, MinLength(8)] public string Password { get; set; } = string.Empty;
        [Required, Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public sealed class UpdateUserRequestDto : UserSaveRequestDtoBase { }

    public sealed class UserSavedDto
    {
        public int UserId { get; set; }
        public bool WelcomeEmailSent { get; set; }
    }
}
