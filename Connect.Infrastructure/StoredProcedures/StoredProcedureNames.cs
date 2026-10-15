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
    }
}
