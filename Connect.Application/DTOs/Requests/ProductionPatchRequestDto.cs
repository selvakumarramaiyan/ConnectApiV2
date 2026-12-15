namespace Connect.Application.DTOs.Requests
{
    public enum ProductionPatchOperation
    {
        ProductionPause = 1,
        AuditCreate = 2,
        AuditEdit = 3,
        AuditPause = 4
    }

    public sealed class ProductionPatchRequestDto
    {
        public ProductionPatchOperation Operation { get; set; }

        public ProductionFieldsRequestDto? Production { get; set; }
        public ProductionAuditRequestDto? Audit { get; set; }
    }
}
