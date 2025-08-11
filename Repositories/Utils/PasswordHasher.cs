using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Utils
{
    public static class PasswordHasher
    {
        private const string Salt = "PasswordHasher:Salt"; // replace with env/config

        public static string Hash(string password)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(Salt));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string hashed)
            => Hash(password) == hashed;
    }
}
