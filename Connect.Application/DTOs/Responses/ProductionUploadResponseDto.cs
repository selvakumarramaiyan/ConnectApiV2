namespace Connect.Application.DTOs.Responses
{
    public class ProductionUploadResponseDto
    {
        public string FileName { get; set; } = string.Empty;
        public int TotalRows { get; set; }
        public int InsertedCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> FailedRecords { get; set; } = new();
    }
}
