namespace Connect.Infrastructure.StoredProcedures
{
    public static class StoredProcedureNames
    {
        public static class Auth
        {
            public const string sp_User_Login = "sp_User_Login";
        }

        public static class LoginHistory
        {
            public const string sp_GetLoginHistoryByUid = "sp_GetLoginHistoryByUid";
        }

        // User Time Spend Stored Procedures
        public static class UserTimeSpend
        {
            public const string sp_GetUserTimeSpendDetails = "sp_GetUserTimeSpendDetails";
        }
        public static class Users
        {
            public const string sp_GetActiveUsers = "sp_GetActiveUsers";
        }
        public static class ProductionUpload
        {
            public const string sp_BulkUploadProduction_Dig = "sp_BulkUploadProduction_Dig";
            public const string UDT_ProductionUpload_Dig = "UDT_ProductionUpload_Dig";
        }
    }
}
