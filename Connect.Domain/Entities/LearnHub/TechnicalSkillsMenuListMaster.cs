namespace Connect.Domain.Entities.LearnHub
{
    public class TechnicalSkillsMenuListMaster
    {
        public int VId { get; set; }
        public string? Training { get; set; }
        public int? ProcessTraining { get; set; }
        public string? Path { get; set; }
        public string? VideoId { get; set; }
        public int? VFlag { get; set; }
        public int? OrderId { get; set; }
        public int? ModuleId { get; set; }
        public int? ParentId { get; set; }
        public int? GrandParentId { get; set; }
        public string? Description { get; set; }
        public int? IsMail { get; set; }
        public int? Active { get; set; }
        public int? IsCompleted { get; set; }
    }
}
