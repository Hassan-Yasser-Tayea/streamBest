using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace StreamBestBLL.Services
{
    public static class GeneralService
    {
        public static string GetHashPassword(string Password)
        {
            if (Password != null)
            {
                using (SHA256 sha = SHA256.Create())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(Password);
                    byte[] hash = sha.ComputeHash(bytes);

                    return Convert.ToBase64String(hash);
                }
            }
            else
            {
                return null;
            }
        }


        public static string GenerateSecureToken(int length = 32)
        {
            byte[] tokenBytes = new byte[length];
            RandomNumberGenerator.Fill(tokenBytes);
            return Convert.ToBase64String(tokenBytes);
        }
    }
}
