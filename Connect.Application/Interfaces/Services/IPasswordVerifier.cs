namespace Connect.Application.Interfaces.Services
{
    public interface IPasswordVerifier
    {
        bool VerifyPassword(string storedPassword, string enteredPassword);
        string EncryptPassword(string password);

        string Decrypt(string pstrText);
    }
}
