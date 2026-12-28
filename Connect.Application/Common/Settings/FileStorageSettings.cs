namespace Connect.Application.Common.Settings
{

    public class FileStorageSettings
    {
        public const string SectionName = "FileStorage";

        public string RootPath { get; set; } = string.Empty;
        public string EmployeeGalleryPath { get; set; } = string.Empty;
        public string SoftSkillsArchivesPath { get; set; } = string.Empty;
        public string TemplateForMissingProductionUpload { get; set; } = string.Empty;
    }
}
