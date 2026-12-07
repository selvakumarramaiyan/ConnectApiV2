namespace Connect.Application.DTOs.Responses
{
    public class AgencyResponseDto
    {
        public int AgencyID { get; set; }
        public string AgencyName { get; set; } = string.Empty;
        public int Active { get; set; }
    }
}
