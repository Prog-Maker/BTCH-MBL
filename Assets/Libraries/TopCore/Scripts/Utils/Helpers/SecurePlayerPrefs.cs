using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class SecurePlayerPrefs
{
    private const int MAX_KEY_LENGTH = 16;
    public const bool ENCRYPT_KEYS = true;
    public const bool ENCRYPT_VALUES = true;
    private const string ENCRYPTION_KEY = "*3pdu*ArN0W&K#Vw";

    public static void SetString(string key, string value)
    {
        if (ENCRYPT_KEYS)
        {
            key = Encrypt(key);
        }

        if (ENCRYPT_VALUES)
        {
            value = Encrypt(value);
        }

        PlayerPrefs.SetString(key, value);
    }

    public static string GetString(string key, string defaultValue = "")
    {
        if (ENCRYPT_KEYS)
        {
            key = Encrypt(key);
        }

        if (!PlayerPrefs.HasKey(key))
        {
            return defaultValue;
        }

        string value = PlayerPrefs.GetString(key);
        if (ENCRYPT_VALUES)
        {
            value = Decrypt(value);
        }

        return value;
    }

    public static void SetInt(string key, int value)
    {
        SetString(key, value.ToString());
    }

    public static int GetInt(string key, int defaultValue = 0)
    {
        string value = GetString(key, defaultValue.ToString());
        return int.TryParse(value, out int result) ? result : defaultValue;
    }

    public static void SetFloat(string key, float value)
    {
        SetString(key, value.ToString(CultureInfo.InvariantCulture));
    }

    public static float GetFloat(string key, float defaultValue = 0f)
    {
        string value = GetString(key, defaultValue.ToString(CultureInfo.InvariantCulture));
        return float.TryParse(value, out float result) ? result : defaultValue;
    }

    public static bool HasKey(string key)
    {
        if (ENCRYPT_KEYS)
        {
            key = Encrypt(key);
        }

        return PlayerPrefs.HasKey(key);
    }

    public static void DeleteKey(string key)
    {
        if (ENCRYPT_KEYS)
        {
            key = Encrypt(key);
        }

        PlayerPrefs.DeleteKey(key);
    }

    public static void DeleteAll()
    {
        PlayerPrefs.DeleteAll();
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }

    private static string Encrypt(string plainText)
    {
        byte[] data = Encoding.UTF8.GetBytes(plainText);
        using var aes = Aes.Create();
        aes.Key = EnsureKeyLength(ENCRYPTION_KEY, MAX_KEY_LENGTH);
        aes.IV = new byte[16]; // Для простоты используем нулевой IV
        var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        byte[] encryptedData = encryptor.TransformFinalBlock(data, 0, data.Length);
        return Convert.ToBase64String(encryptedData);
    }

    private static string Decrypt(string encryptedText)
    {
        byte[] data = Convert.FromBase64String(encryptedText);
        using var aes = Aes.Create();
        aes.Key = EnsureKeyLength(ENCRYPTION_KEY, MAX_KEY_LENGTH);
        aes.IV = new byte[16]; // Для простоты используем нулевой IV
        var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        byte[] decryptedData = decryptor.TransformFinalBlock(data, 0, data.Length);
        return Encoding.UTF8.GetString(decryptedData);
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