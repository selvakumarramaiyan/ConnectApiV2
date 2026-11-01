using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public class ChangePasswordRequestDto
    {
        [Required]
        public string UserInput { get; set; } = string.Empty;       // username or email, same as login

        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;


        // Step 2 only
        public Guid? MfaChallengeId { get; set; }   // match the type of MfaChallengeId in your entity
        public string? Otp { get; set; }
    }
}
