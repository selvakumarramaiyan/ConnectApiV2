using System.ComponentModel.DataAnnotations;


namespace Connect.Application.DTOs.Requests
{
    public class PasswordSetOrResetRequestDto
    {
        [Required]
        public string UserInput { get; set; } = string.Empty;       // username or email, same as login   
        [Required]
        [MinLength(8)]
        [EncryptedPassword]
        public string NewPassword { get; set; } = string.Empty;
        [Required]
        [EncryptedPassword]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
        public bool IsNewLogin { get; set; } = false;
        // Step 2 only
        public Guid? MfaChallengeId { get; set; }   // match the type of MfaChallengeId in your entity
        public string? Otp { get; set; }

    }
    public class PasswordChangeRequestDto
    {

        [Required]
        [EncryptedPassword]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [EncryptedPassword]
        public string NewPassword { get; set; } = string.Empty;
        [Required]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
        [EncryptedPassword]
        public string ConfirmPassword { get; set; } = string.Empty;


    }


    public class EncryptedPasswordAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is not string password || string.IsNullOrWhiteSpace(password))
                return false;

            try
            {
                var encryptedBytes = Convert.FromBase64String(password);

                // Basic check: Base64 must contain encrypted data.
                return encryptedBytes.Length > 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public override string FormatErrorMessage(string name)
        {
            return $"{name} must be encrypted.";
        }
    }

}
