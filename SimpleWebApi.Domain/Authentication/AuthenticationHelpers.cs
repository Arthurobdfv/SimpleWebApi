using SimpleWebApi.Domain.Models;
using SimpleWebApi.Infra.Models;
using System.Security.Cryptography;

namespace SimpleWebApi.Domain.Authentication
{
    public static class AuthenticationHelpers
    {
        public static User HashPassword(this User user, string password)
        {
            var salt = GenerateSalt();
            user.Salt = Convert.ToBase64String(salt);
            user.PasswordHash = ComputeHash(password, user.Salt);
            return user;
        }

        private static byte[] GenerateSalt()
        {
            var rng = RandomNumberGenerator.Create();
            var salt = new byte[24];
            rng.GetBytes(salt);
            return salt;
        }

        public static string ComputeHash(string password, string saltString)
        {
            var salt = Convert.FromBase64String(saltString);
            using var hashGenerator = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256);
            var hash = hashGenerator.GetBytes(24);
            return Convert.ToBase64String(hash);
        }
    }
}
