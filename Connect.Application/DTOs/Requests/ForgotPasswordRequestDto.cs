using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public sealed class ForgotPasswordRequestDto
    {
        [Required]
        [EmailAddress]
        [MaxLength(320)]
        public string Email { get; set; } = string.Empty;
    }

    
}
