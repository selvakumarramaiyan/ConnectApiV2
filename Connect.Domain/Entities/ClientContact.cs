

namespace Connect.Domain.Entities
{
    public class ClientContact
    {
        public int Ccid { get; set; }
        public int ClientId { get; set; }
        public string ContactName { get; set; } = null!;
        public string? Designation { get; set; }
        public string? Code { get; set; }
        public string? ContactNumber { get; set; }
        public string? Extension { get; set; }
        public string? EmailId { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedById { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? UpdatedById { get; set; }
        public string? UpdatedByName { get; set; }
        public string? Description { get; set; }
        public int Active { get; set; }
    }
}
