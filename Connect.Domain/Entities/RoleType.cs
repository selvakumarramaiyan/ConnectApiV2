namespace Connect.Domain.Entities
{
    public class RoleType
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public int Active { get; set; }
    }
}