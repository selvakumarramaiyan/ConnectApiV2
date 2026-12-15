namespace Connect.Application.DTOs.Responses
{
    public sealed class ProductionUpsertResponseDto
    {
        public int ProductionId { get; set; }
        public bool IsCreated { get; set; }
        public string Operation { get; set; } = string.Empty;
    }
}
