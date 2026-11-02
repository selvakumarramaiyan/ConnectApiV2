namespace Connect.Infrastructure.StoredProcedures
{
    public static class StoredProcedureNames
    {
        public static class Auth
        {
           public const string SP_ManageRefreshToken = "[dbo].[SP_ManageRefreshToken_Dig]";
           public const string SP_ApplySecurityProtocolLoginCheck_Dig = "[dbo].[SP_ApplySecurityProtocolLoginCheck_Dig]";
           public const string SP_InsertPasswordRetrievalLog_Dig ="[dbo].[SP_InsertPasswordRetrievalLog_Dig]";
           public const string SP_GetRefreshTokenByHash = "[dbo].[SP_GetRefreshTokenByHash_Dig]";
        }
       
        // User Time Spend Stored Procedures
        public static class UserTimeSpend
        {
            public const string sp_GetUserTimeSpendDetails = "sp_GetUserTimeSpendDetails";
        }
        public static class Users
        {
            public const string sp_GetActiveUsers = "sp_GetActiveUsers";
            public const string SP_GetActiveUser = "[dbo].[SP_GetActiveUser_Dig]";
            public const string SP_User_Client_Assign = "[dbo].[SP_User_Client_Assign]";
            public const string SP_User_Client_Update = "[dbo].[SP_User_Client_Update]";
        }
        public static class ProductionUpload
        {
            public const string sp_BulkUploadProduction_Dig = "sp_BulkUploadProduction_Dig";
            public const string UDT_ProductionUpload_Dig = "UDT_ProductionUpload_Dig";
        }
        public static class ClientDemographics
        {
            public const string sp_UpsertClientDemographics_Dig = "sp_UpsertClientDemographics_Dig";
            public const string sp_GetClientDemographics_Dig = "sp_GetClientDemographics_Dig";
        }
    }
}
