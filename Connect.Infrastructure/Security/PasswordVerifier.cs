using Connect.Application.Interfaces.Services;
using System.Security.Cryptography;
using System.Text;

namespace Connect.Infrastructure.Security
{
    public sealed class PasswordVerifier : IPasswordVerifier
    {
        public bool VerifyPassword(string storedPassword, string enteredPassword)
        {
            if (string.IsNullOrEmpty(storedPassword) || string.IsNullOrEmpty(enteredPassword))
            {
                return false;
            }
            //already encrpted
            string encryptedPassword = EncryptPassword(enteredPassword);

            //string value = Decrypt(storedPassword);

            byte[] storedBytes;
            byte[] encryptedBytes;

            try
            {
                storedBytes = Convert.FromBase64String(storedPassword);
                encryptedBytes = Convert.FromBase64String(encryptedPassword);
            }
            catch (FormatException)
            {
                return false;
            }

            return CryptographicOperations.FixedTimeEquals(storedBytes, encryptedBytes);
        }

        public string EncryptPassword(string pstrText)
        {
            string pstrEncrKey = "1239;[pewGKG)NisarFidesTech";
            byte[] byKey = Encoding.UTF8.GetBytes(pstrEncrKey.Substring(0, 8));
            byte[] IV = { 18, 52, 86, 120, 144, 171, 205, 239 };
            using DES des = DES.Create();
            byte[] inputByteArray = Encoding.UTF8.GetBytes(pstrText);
            using MemoryStream ms = new MemoryStream();
            using (CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(byKey, IV), CryptoStreamMode.Write))
            {
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
            }

            return Convert.ToBase64String(ms.ToArray());
        }

        public  string Decrypt(string pstrText)
        {
            string pstrEncrKey = "1239;[pewGKG)NisarFidesTech";

            byte[] byKey = Encoding.UTF8.GetBytes(pstrEncrKey.Substring(0, 8));

            byte[] IV = { 18, 52, 86, 120, 144, 171, 205, 239 };

            byte[] inputByteArray = Convert.FromBase64String(pstrText);

            using DES des = DES.Create();
            using MemoryStream ms = new MemoryStream();

            using (CryptoStream cs = new CryptoStream(
                ms,
                des.CreateDecryptor(byKey, IV),
                CryptoStreamMode.Write))
            {
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
            }

            return Encoding.UTF8.GetString(ms.ToArray());
        }
    }
}
