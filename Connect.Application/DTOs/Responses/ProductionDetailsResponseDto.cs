namespace Connect.Application.DTOs.Responses
{
    public sealed class ProductionDetailsResponseDto : ProductionListResponseDto
    {
        // Production Details
        public int? PrevProdId { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public string? ProcessComments { get; set; }

        // Audit Details
        public string? QcStart { get; set; }
        public string? QcEnd { get; set; }
        public string? IssueDescription { get; set; }
        public string? AuditError { get; set; }
        public int? AuditErrorCount { get; set; }
        public string? AuditPrevProdId { get; set; }
    }
}