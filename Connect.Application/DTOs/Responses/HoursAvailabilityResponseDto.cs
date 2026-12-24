namespace Connect.Application.DTOs.Responses
{
    public class HoursAvailabilityResponseDto
    {
        public int HId { get; set; }
        public int MonthId { get; set; }
        public string? Month { get; set; }
        public int Year { get; set; }
        public decimal? HrsAvl { get; set; }
        public decimal? FteBilled { get; set; }
        public int ClientId { get; set; }
        public bool? Active { get; set; }
    }
}
