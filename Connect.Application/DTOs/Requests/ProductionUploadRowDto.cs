namespace Connect.Application.DTOs.Requests
{
    public class ProductionUploadRowDto
    {
        public int RowNumber { get; set; }
        public DateTime ReceivedDate { get; set; }
        public DateTime ProcessedDate { get; set; }
        public string Process { get; set; } = string.Empty;
        public string SubProcess { get; set; } = string.Empty;
        public string? ClientName { get; set; }
        public string? EmailSubject { get; set; }
        public int Count { get; set; }
        public string? Status { get; set; }
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public string ProcessTime { get; set; } = string.Empty;
        public string ProcessedBy { get; set; } = string.Empty;
        public string? ProcessComments { get; set; }
        public string ActivityId { get; set; } = string.Empty;
        public int ProcessMin { get; set; }
        public decimal ProcessMinDecimal { get; set; }
    }
}
