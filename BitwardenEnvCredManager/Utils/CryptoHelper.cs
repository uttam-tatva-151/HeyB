using System.Security.Cryptography;
using System.Text;

namespace BitwardenEnvCredManager.Utils
{
    public static class CryptoHelper
    {

        /// <summary>
        /// Encrypts plain text using RSA public key.
        /// </summary>
        public static string Encrypt(string plainText, string publicKey)
        {
            using RSA rsa = RSA.Create();
            rsa.ImportRSAPublicKey(Convert.FromBase64String(publicKey), out _);

            byte[] data = Encoding.UTF8.GetBytes(plainText);
            byte[] encryptedData = rsa.Encrypt(data, RSAEncryptionPadding.OaepSHA256);

            return Convert.ToBase64String(encryptedData);
        }
    }
}