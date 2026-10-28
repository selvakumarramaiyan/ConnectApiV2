using System.ComponentModel.DataAnnotations;

namespace Connect.Application.DTOs.Requests
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Username or Mail is required.")]
        public string UserInput { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}
