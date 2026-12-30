namespace Connect.Infrastructure.StoredProcedures
{
    public static class StoredProcedureNames
    {
        public static class Auth
        {
            public const string SP_ManageRefreshToken_Dig = "[Conn].[SP_ManageRefreshToken_Dig]";
            public const string SP_ApplySecurityProtocolLoginCheck_Dig = "[Conn].[SP_ApplySecurityProtocolLoginCheck_Dig]";
            public const string SP_InsertPasswordRetrievalLog_Dig = "[Conn].[SP_InsertPasswordRetrievalLog_Dig]";
            public const string SP_GetRefreshTokenByHash_Dig = "[Conn].[SP_GetRefreshTokenByHash_Dig]";
        }

        // User Time Spend Stored Procedures
        public static class UserTimeSpend
        {
            public const string sp_GetUserTimeSpendDetails = "sp_GetUserTimeSpendDetails";
        }

        public static class Users
        {
            public const string SP_GetActiveUser_Dig = "[Conn].[SP_GetActiveUser_Dig]";
            public const string SP_GetUserGrid_Dig = "[Conn].[SP_GetUserGrid_Dig]";
            public const string sp_GetClientManagers_Dig = "[Conn].[sp_GetClientManagers_Dig]";
        }

        public static class Production
        {
            public const string sp_Get_Production_Grid_Dig = "Conn.sp_Get_Production_Grid_Dig";
            public const string sp_Get_Production_Users_Dig = "Conn.sp_Get_Production_Users_Dig";
            public const string sp_Get_Production_Assignable_Users_Dig = "Conn.sp_Get_Production_Assignable_Users_Dig";
            public const string sp_Assign_Production_Dig = "Conn.sp_Assign_Production_Dig";
            public const string sp_Delete_Production_Dig = "[Conn].[sp_Delete_Production_Dig]";
            public const string sp_Get_Production_ProcessHierarchy_Dig = "[Conn].[sp_Get_Production_ProcessHierarchy_Dig]";
        }

        public static class ProductionUpload
        {
            public const string sp_BulkUploadProduction_Dig = "sp_BulkUploadProduction_Dig";
            public const string UDT_ProductionUpload_Dig = "UDT_ProductionUpload_Dig";
        }
        public static class Clients
        {
            public const string SP_GetClientGrid_Dig = "[Conn].[SP_GetClientGrid_Dig]";
            public const string SP_GetClientMsaGrid_Dig = "[Conn].[SP_GetClientMsaGrid_Dig]";
            public const string SP_GetClientSowGrid_Dig = "[Conn].[SP_GetClientSowGrid_Dig]";
            public const string SP_GetClientSopGrid_Dig = "[Conn].[SP_GetClientSopGrid_Dig]";
            public const string SP_GetClientOtherDocGrid_Dig = "[Conn].[SP_GetClientOtherDocGrid_Dig]";
            public const string SP_DeleteClientHierarchy_Dig = "[Conn].[SP_DeleteClientHierarchy_Dig]";
        }
        public static class UserClient
        {
            public const string SP_GetUserClientAssign_Dig = "[Conn].[sp_GetUserClientAssign_Dig]";
        }
        public static class ClientContacts
        {
            public const string SP_GetClientContactGrid_Dig = "[Conn].[sp_GetClientContactGrid_Dig]";
        }
        // Add to the matching nested class in StoredProcedureNames
        public static class ClientComplied
        {
            public const string SP_GetClientProcessGrid_Dig = "[Conn].[sp_GetClientProcessGrid_Dig]";
            public const string SP_GetClientSubProcessGrid_Dig = "[Conn].[sp_GetClientSubProcessGrid_Dig]";
        }
        public static class ClientProcessManagers
        {
            public const string SP_GetClientProcessManagerGrid_Dig = "[Conn].[sp_GetClientProcessManagerGrid_Dig]";
        }
        public static class Activities
        {
            public const string SP_GetClientActivityGrid_Dig = "[Conn].[sp_GetClientActivityGrid_Dig]";
        }
        public static class CAPA
        {
            public const string SP_GetCAPALogGrid_Dig = "[Conn].[SP_GetCAPALogGrid_Dig]";
        }
        public static class Reports
        {
            public const string sp_Consolidated_Report_Dig = "[Conn].[sp_Consolidated_Report_Dig]";
            public const string sp_GetEOBDailyReport_Dig = "[Conn].[sp_GetEOBDailyReport_Dig]";
            public const string sp_GetEOBMonthlyReport_Dig = "[Conn].[sp_GetEOBMonthlyReport_Dig]";
            public const string sp_Utilization_Report_Dig = "[Conn].[sp_Utilization_Report_Dig]";
            public const string sp_MIS_Report_Dig = "[Conn].[sp_MIS_Report_Dig]";
            public const string sp_Client_Profile_Report_Dig = "[Conn].[sp_Client_Profile_Report_Dig]";
            public const string sp_CAPALog_Report_Dig = "[Conn].[sp_CAPALog_Report_Dig]";
        }

        public static class TechnicalSkills
        {
            public const string sp_GetTechnicalSkillsTrainingGrid_Dig = "[LHub].[sp_GetTechnicalSkillsTrainingGrid_Dig]";
            public const string sp_GetTechnicalSkillsSubmoduleGrid_Dig = "[LHub].[sp_GetTechnicalSkillsSubmoduleGrid_Dig]";
            public const string sp_SaveTechnicalSkillsSubmodule_Dig = "[LHub].[sp_SaveTechnicalSkillsSubmodule_Dig]";
            public const string sp_GetTechnicalSkillsCourseGrid_Dig = "[LHub].[sp_GetTechnicalSkillsCourseGrid_Dig]";
            public const string sp_CreateTechnicalSkillsCourse_Dig = "[LHub].[sp_CreateTechnicalSkillsCourse_Dig]";
            public const string sp_DeleteTechnicalSkillsHierarchy_Dig = "[LHub].[sp_DeleteTechnicalSkillsHierarchy_Dig]";
        }

        public static class SoftSkills
        {
            public const string sp_Save_TDS_Module_Dig = "LHub.sp_Save_TDS_Module_Dig";
            public const string sp_Save_TDS_Subprocess_Dig = "LHub.sp_Save_TDS_Subprocess_Dig";
            public const string sp_Update_TDS_VideoPlayback_Dig = "LHub.sp_Update_TDS_VideoPlayback_Dig";
            public const string sp_Complete_TDS_VideoPlayback_Dig = "LHub.sp_Complete_TDS_VideoPlayback_Dig";
            public const string sp_Get_TDS_VideoCertificateProgress_Dig = "LHub.sp_Get_TDS_VideoCertificateProgress_Dig";
            public const string sp_Get_TDS_Dashboard_Dig = "[LHub].[sp_Get_TDS_Dashboard_Dig]";
            public const string sp_Get_TDS_DashboardVideoGrid_Dig = "[LHub].[sp_Get_TDS_DashboardVideoGrid_Dig]";
            public const string sp_GetSoftSkillsTrainingGrid_Dig = "LHub.sp_GetSoftSkillsTrainingGrid_Dig";
            public const string sp_GetSoftSkillsArchivesGrid_Dig = "[LHub].[sp_GetSoftSkillsArchivesGrid_Dig]";
            public const string sp_DeleteTDSMenuHierarchy_Dig = "[LHub].[sp_DeleteTDSMenuHierarchy_Dig]";
        }

        public static class RoleTypes
        {
            public const string SP_GetRoleTypesGrid_Dig = "[Conn].[sp_Get_RoleTypes_Grid_Dig]";
        }

        public static class AnalyticsByProcessor
        {
            public const string sp_Get_EmployeeMonitorProductionReport_Dig = "[PConn].[sp_Get_EmployeeMonitorProductionReport_Dig]";
        }

        public static class Dashboard
        {
            public const string sp_Get_Hours_Availability_Dig = "[PConn].[sp_Get_Hours_Availability_Dig]";
            public const string sp_GetRequiredFTE_Dig = "[PConn].[sp_GetRequiredFTE_Dig]";
        }
    }
}
