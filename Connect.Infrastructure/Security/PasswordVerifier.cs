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
           
            byte[] storedBytes;
            byte[] encryptedBytes;

            try
            {
                storedBytes = Convert.FromBase64String(storedPassword);
                encryptedBytes = Convert.FromBase64String(enteredPassword);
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
            if (string.IsNullOrWhiteSpace(pstrText))
            {
                throw new ArgumentException(
                    "Encrypted text cannot be empty.",
                    nameof(pstrText));
            }
            try
            {
                // Decode URL-encoded characters such as %2B, %2F and %3D.
                pstrText = Uri.UnescapeDataString(pstrText.Trim());

                pstrText = pstrText.Replace(" ", "+");
                // Support Base64URL values if '-' and '_' are present.
                pstrText = pstrText
                    .Replace("-", "+")
                    .Replace("_", "/");

                // Restore missing Base64 padding.
                switch (pstrText.Length % 4)
                {
                    case 2:
                        pstrText += "==";
                        break;

                    case 3:
                        pstrText += "=";
                        break;

                    case 1:
                        throw new FormatException(
                            "The encrypted value has an invalid Base64 length.");
                }

                string pstrDecrKey = "1239;[pewGKG)NisarFidesTech";
                byte[] byKey = { };
                byte[] IV = { 18, 52, 86, 120, 144, 171, 205, 239 };
                byte[] inputByteArray = new byte[pstrText.Length];
                byKey = System.Text.Encoding.UTF8.GetBytes(pstrDecrKey.Substring(0, 8));
                //DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Convert.FromBase64String(pstrText);
                using var des = DES.Create();
                using var ms = new MemoryStream();
                using (var cs = new CryptoStream(ms, des.CreateDecryptor(byKey, IV), CryptoStreamMode.Write))
                {
                    cs.Write(inputByteArray, 0, inputByteArray.Length);
                    cs.FlushFinalBlock();
                }
                return System.Text.Encoding.UTF8.GetString(ms.ToArray());

            }
            catch (FormatException ex)
            {
                throw new FormatException(
                    "The activation value is not a valid encrypted Base64 string.",
                    ex);
            }
            catch (CryptographicException ex)
            {
                throw new CryptographicException(
                    "The activation value could not be decrypted. " +
                    "It may be corrupted or encrypted with a different key.",
                    ex);
            }

        }
    }
}
