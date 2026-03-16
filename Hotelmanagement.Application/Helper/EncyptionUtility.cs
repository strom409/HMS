using System.Security.Cryptography;
using System.Text;

namespace Hotelmanagement.Application.Helper
{
    public static class EncyptionUtility
    {
        // Corrected IV to be 16 bytes for AES
        private static readonly byte[] IV = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF, 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF };

        public static string Encrypt(string stringToEncrypt, string _Key = "vASPQkubeC4Xj49de6QRbfUvHGN1gYAj7eP")
        {
            string strKey;
            try
            {
                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(_Key.Left(16)); // AES requires a key of 16, 24, or 32 bytes
                    aes.IV = IV;

                    byte[] inputByteArray = Encoding.UTF8.GetBytes(stringToEncrypt);
                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(inputByteArray, 0, inputByteArray.Length);
                            cs.FlushFinalBlock();
                            strKey = Convert.ToBase64String(ms.ToArray());
                        }
                    }
                    return strKey.Left(strKey.Length - 1).Replace("/", "_").Replace("+", "-");
                }
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public static string Decrypt(string stringToDecrypt, string _Key = "vASPQkubeC4Xj49de6QRbfUvHGN1gYAj7eP")
        {
            stringToDecrypt = stringToDecrypt.Replace("_", "/").Replace("-", "+");
            stringToDecrypt += "=";

            byte[] inputByteArray;
            try
            {
                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(_Key.Left(16)); // AES requires a key of 16, 24, or 32 bytes
                    aes.IV = IV;

                    inputByteArray = Convert.FromBase64String(stringToDecrypt);
                    using (var ms = new MemoryStream())
                    {
                        using (var cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(inputByteArray, 0, inputByteArray.Length);
                            cs.FlushFinalBlock();
                            return Encoding.UTF8.GetString(ms.ToArray());
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
        }

        public static string Left(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            maxLength = Math.Abs(maxLength);

            return value.Length <= maxLength
                    ? value
                    : value.Substring(0, maxLength)
                    ;
        }
    }
}
