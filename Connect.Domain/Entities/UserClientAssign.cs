
namespace Connect.Domain.Entities
{
    public class UserClientAssign
    {
        public int Cid { get; set; }
        public int? UserId { get; set; }
        public string? ClientId { get; set; }
        public bool? Active { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
