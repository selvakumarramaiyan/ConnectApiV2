
namespace Connect.Application.DTOs.Responses
{
    public class UserDropdownResponseDto
    {
        public int User_ID { get; set; }
        public string? Username { get; set; }
        public string? First_Name { get; set; }
        public string? Last_Name { get; set; }
        public string FullName { get; set; } = string.Empty;
    }
}
