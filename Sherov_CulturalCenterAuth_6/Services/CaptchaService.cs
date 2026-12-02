using System;
using System.Text;

namespace Sherov_CulturalCenterAuth_6.Services
{
    internal class CaptchaService
    {
        private static readonly Random _random = new Random();
        private const string _allowedChars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

        public static string GenerateCaptchaCode(int length)
        {
            StringBuilder builder = new StringBuilder(length);
            for (int i = 0; i < length; i++)
            {
                builder.Append(_allowedChars[_random.Next(_allowedChars.Length)]);
            }
            return builder.ToString();
        }
    }
}