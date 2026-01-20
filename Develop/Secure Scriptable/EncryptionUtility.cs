using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class EncryptionUtility
{
    private const string ENCRYPTION_KEY = "your-encryption-key"; // Должен быть секретным

    public static byte[] Encrypt(string plainText)
    {
        using (AesManaged aes = new AesManaged())
        {
            aes.Key = EnsureKeyLength(ENCRYPTION_KEY, 32);
            aes.GenerateIV();
            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using (var memoryStream = new MemoryStream())
            {
                memoryStream.Write(aes.IV, 0, aes.IV.Length);
                using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                using (var streamWriter = new StreamWriter(cryptoStream))
                {
                    streamWriter.Write(plainText);
                }
                return memoryStream.ToArray();
            }
        }
    }

    public static string Decrypt(byte[] cipherText)
    {
        using (AesManaged aes = new AesManaged())
        {
            aes.Key = EnsureKeyLength(ENCRYPTION_KEY, 32);
            using (var memoryStream = new MemoryStream(cipherText))
            {
                byte[] iv = new byte[16];
                memoryStream.Read(iv, 0, iv.Length);
                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                using (var streamReader = new StreamReader(cryptoStream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }
    }

    private static byte[] EnsureKeyLength(string key, int length)
    {
        byte[] keyBytes = Encoding.UTF8.GetBytes(key);
        if (keyBytes.Length < length)
        {
            Array.Resize(ref keyBytes, length);
        }
        else if (keyBytes.Length > length)
        {
            Array.Resize(ref keyBytes, length);
        }

        return keyBytes;
    }
}