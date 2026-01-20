using UnityEngine;
using System.IO;

public static class ScriptableObjectEncryptor
{
    public const string ENCRYPTION_KEY = "your-encryption-key";

    public static void EncryptAndSave<T>(ISaveableScriptableObject scriptableObject, string path) where T : ScriptableObject, ISaveableScriptableObject
    {
        scriptableObject.OnBeforeSerialize();
        string json = JsonUtility.ToJson(scriptableObject);
        byte[] encryptedData = EncryptionUtility.Encrypt(json);
        File.WriteAllBytes(path, encryptedData);
    }

    public static T LoadAndDecrypt<T>(string path) where T : ScriptableObject, ISaveableScriptableObject
    {
        if (!File.Exists(path))
        {
            Debug.LogError("File not found: " + path);
            return null;
        }

        byte[] encryptedData = File.ReadAllBytes(path);
        string decryptedJson = EncryptionUtility.Decrypt(encryptedData);
        T scriptableObject = ScriptableObject.CreateInstance<T>();
        JsonUtility.FromJsonOverwrite(decryptedJson, scriptableObject);
        scriptableObject.OnAfterDeserialize();
        return scriptableObject;
    }
}