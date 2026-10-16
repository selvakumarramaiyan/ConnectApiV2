namespace Connect.Application.DTOs.Responses
{
    public class UserTimeSpendDetailsResponseDto
    {
        public UserMasterResponseDto? User { get; set; }
        public List<UserTimeSpendResponseDto> TimeSpend { get; set; } = new();
    }
}
