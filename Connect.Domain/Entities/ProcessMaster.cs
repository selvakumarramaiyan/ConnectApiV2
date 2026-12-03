
namespace Connect.Domain.Entities
{
    public class ProcessMaster
    {
        public int Id { get; set; }                  // PrId
        public string? ProcessName { get; set; }     // Practice
        public int? Active { get; set; }
        public DateTime? CreatedOn { get; set; }
        public int? CreatedBy { get; set; }          // CreatedBydD
        public DateTime? ModifiedOn { get; set; }
        public int? ModifiedBy { get; set; }         // ModifiedById
    }
}
