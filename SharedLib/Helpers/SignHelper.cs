using System.Text;
using System.Security.Cryptography;
using System.Text.Json;

namespace SharedLib.Helpers;

    public static class SignHelper
    {
        public static string CreateSign(string json, string salt)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(salt)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(json));
                return Convert.ToBase64String(hash);
            }

        }
    }
