namespace Connect.Infrastructure.StoredProcedures
{
    public static class StoredProcedureNames
    {
        public static class Auth
        {
           public const string SP_ManageRefreshToken = "[Conn].[SP_ManageRefreshToken_Dig]";
           public const string SP_ApplySecurityProtocolLoginCheck_Dig = "[Conn].[SP_ApplySecurityProtocolLoginCheck_Dig]";
           public const string SP_InsertPasswordRetrievalLog_Dig ="[Conn].[SP_InsertPasswordRetrievalLog_Dig]";
           public const string SP_GetRefreshTokenByHash = "[Conn].[SP_GetRefreshTokenByHash_Dig]";
        }
       
        // User Time Spend Stored Procedures
        public static class UserTimeSpend
        {
            public const string sp_GetUserTimeSpendDetails = "sp_GetUserTimeSpendDetails";
        }
        public static class Users
        {          
            public const string SP_GetActiveUser = "[Conn].[SP_GetActiveUser_Dig]";
            public const string SP_User_Client_Assign = "[Conn].[SP_User_Client_Assign]";
            public const string SP_User_Client_Update = "[Conn].[SP_User_Client_Update]";
        }
        public static class ProductionUpload
        {
            public const string sp_BulkUploadProduction_Dig = "sp_BulkUploadProduction_Dig";
            public const string UDT_ProductionUpload_Dig = "UDT_ProductionUpload_Dig";
        }
   
    }
}
