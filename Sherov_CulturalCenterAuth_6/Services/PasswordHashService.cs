using System;
using System.Security.Cryptography;
using System.Text;

namespace Sherov_CulturalCenterAuth_6.Services
{
    internal class PasswordHashService
    {
        public static string ComputeSha256Hash(string plainPassword)
        {
            if (string.IsNullOrEmpty(plainPassword))
            {
                return string.Empty;
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(plainPassword);
                byte[] hashBytes = sha256.ComputeHash(passwordBytes);
                return BitConverter.ToString(hashBytes).Replace("-", string.Empty);
            }
        }
    }
}