using System.Security.Cryptography;
using System.Text;

namespace Core.Utilities.Security.Hashing
{
    public class HashingHelper
    {
        private const int SaltSize = 16;
        private const int HashSize = 64;
        private const int Iterations = 210_000;

        // Eski kayıtlarda salt, HMACSHA512'nin 128 baytlık anahtarıydı.
        private const int LegacySaltSize = 128;

        public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            passwordSalt = RandomNumberGenerator.GetBytes(SaltSize);
            passwordHash = Pbkdf2(password, passwordSalt);
        }

        public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            if (string.IsNullOrEmpty(password) || passwordHash == null || passwordSalt == null)
            {
                return false;
            }

            var computedHash = passwordSalt.Length == LegacySaltSize
                ? HMACSHA512.HashData(passwordSalt, Encoding.UTF8.GetBytes(password))
                : Pbkdf2(password, passwordSalt);

            return CryptographicOperations.FixedTimeEquals(computedHash, passwordHash);
        }

        private static byte[] Pbkdf2(string password, byte[] salt) =>
            Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA512, HashSize);
    }
}
