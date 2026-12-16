namespace Connect.Application.DTOs.Requests.LearnHub
{
    public class SoftSkillsProcessGridDto
    {
        public int VId { get; set; }
        public string Training { get; set; } = string.Empty;
        public int? Active { get; set; }
    }

    public class SoftSkillsModuleGridDto
    {
        public int VId { get; set; }
        public string Training { get; set; } = string.Empty;
        public int? ProcessTraining { get; set; }
        public int? ParentId { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public int? Active { get; set; }
    }

    public class SoftSkillsSubprocessGridDto
    {
        public int VId { get; set; }
        public string Training { get; set; } = string.Empty;
        public int? ProcessTraining { get; set; }
        public int? ParentId { get; set; }
        public string ProcessName { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public string? VideoId { get; set; }
        public int? VFlag { get; set; }
        public int? OrderId { get; set; }
        public bool IsVideo { get; set; }
        public int? Active { get; set; }
    }
}
