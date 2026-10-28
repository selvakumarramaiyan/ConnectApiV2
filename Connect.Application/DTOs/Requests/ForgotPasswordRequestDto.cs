using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Connect.Application.DTOs.Requests
{
    public sealed class ForgotPasswordRequestDto
    {
        [Required(ErrorMessage = "Username or Mail is required.")]
        public string UserInput { get; set; } = string.Empty;
    }

    
}
