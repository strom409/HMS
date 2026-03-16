using System.Security.Cryptography;
using System.Text;

namespace Hotelmanagement.Application.Helper
{
    public static class PasswordUtilities
    {
        private static readonly Random random = new Random();
        private const string characters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789@#!&?";

        public static string GenerateRandomString(int length)
        {
            StringBuilder stringBuilder = new StringBuilder();

            for (int i = 0; i < length; i++)
            {
                int index = random.Next(characters.Length);
                stringBuilder.Append(characters[index]);
            }

            return stringBuilder.ToString();
        }
        public static string GenerateSalt()
        {
            // Generate a random salt
            byte[] saltBytes = new byte[128 / 8];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            string salt = Convert.ToBase64String(saltBytes);
            return salt;
        }
        /// <summary>
        /// Method to hash password with salt and encryption key
        /// </summary>
        /// <param name="password"></param>
        /// <param name="salt"></param>
        /// <param name="encryptionKey"></param>
        /// <returns></returns>
        public static string HashPassword(string password, string salt, string encryptionKey)
        {
#pragma warning disable CS8604 // Possible null reference argument.
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(encryptionKey)))
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password + salt);
                byte[] hashedBytes = hmac.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hashedBytes);
            }
#pragma warning restore CS8604 // Possible null reference argument.
        }
    }
}
