namespace Connect.Domain.Entities
{
    public class ClientProcessManager
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int ProcessId { get; set; }
        public int ManagerUserId { get; set; }  
        public int UserId { get; set; }
        public int Active { get; set; } = 1;
        public int? CreatedById { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? ModifiedById { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
