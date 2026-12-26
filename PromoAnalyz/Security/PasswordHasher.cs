using System;
using System.Security.Cryptography;

namespace PromoAnalyz.Security
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static (byte[] Hash, byte[] Salt) HashPassword(string password)
        {
            var salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(salt);

            return (Derive(password, salt), salt);
        }

        public static bool Verify(string password, byte[] storedHash, byte[] storedSalt)
        {
            if (password == null || storedHash == null || storedSalt == null)
                return false;

            var computed = Derive(password, storedSalt);
            if (computed.Length != storedHash.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < computed.Length; i++)
                diff |= computed[i] ^ storedHash[i];

            return diff == 0;
        }

        private static byte[] Derive(string password, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations))
                return pbkdf2.GetBytes(HashSize);
        }
    }
}