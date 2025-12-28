using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using FileManagement.Core.Settings;
using Microsoft.Extensions.Options;

namespace FileManagement.Infrastructure.Security
{
    public class FileEncryptor
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;
        private const int KeySize = 32; // 256 bits
        private const int IVSize = 16;  // 128 bits

        public FileEncryptor(IOptions<SecuritySettings> securitySettings)
        {
            var settings = securitySettings.Value;
            _key = GetValidKey(settings.EncryptionKey, KeySize);
            _iv = GetValidKey(settings.EncryptionIV, IVSize);
            
            // If no key/IV is provided, generate and log them
            if (string.IsNullOrEmpty(settings.EncryptionKey) || string.IsNullOrEmpty(settings.EncryptionIV))
            {
                _key = GenerateRandomBytes(KeySize);
                _iv = GenerateRandomBytes(IVSize);
                
                // In production, you should store these values securely
                Console.WriteLine($"WARNING: Using auto-generated encryption key. For production, set these in appsettings.json:");
                Console.WriteLine($"EncryptionKey: {Convert.ToBase64String(_key)}");
                Console.WriteLine($"EncryptionIV: {Convert.ToBase64String(_iv)}");
            }
        }

        public byte[] Encrypt(byte[] data)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV = _iv;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            {
                cs.Write(data, 0, data.Length);
            }

            return ms.ToArray();
        }

        public byte[] Decrypt(byte[] encryptedData)
        {
            try
            {
                using var aes = Aes.Create();
                aes.Key = _key;
                aes.IV = _iv;

                using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using var ms = new MemoryStream(encryptedData);
                using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
                using var result = new MemoryStream();
                cs.CopyTo(result);
                return result.ToArray();
            }
            catch (CryptographicException ex)
            {
                throw new InvalidOperationException("Failed to decrypt data. The encryption key or IV may be incorrect.", ex);
            }
        }

        private static byte[] GetValidKey(string input, int requiredSize)
        {
            if (string.IsNullOrEmpty(input))
                return GenerateRandomBytes(requiredSize);

            var keyBytes = new byte[requiredSize];
            var sourceBytes = Encoding.UTF8.GetBytes(input);
            
            // If input is too short, pad with zeros
            // If input is too long, truncate
            Array.Copy(
                sourceBytes, 
                keyBytes, 
                Math.Min(requiredSize, sourceBytes.Length)
            );
            
            return keyBytes;
        }

        private static byte[] GenerateRandomBytes(int length)
        {
            var bytes = new byte[length];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return bytes;
        }
    }
}
