using System;
using UnityEngine;
using System.IO;

public static class ScriptableObjectLoader
{
 public static void LoadEncryptedScriptables(ScriptableObject[] scriptableObjects, string basePath)
    {
        foreach (var scriptableObject in scriptableObjects)
        {
            if (scriptableObject is ISaveableScriptableObject saveableScriptableObject)
            {
                Type type = scriptableObject.GetType();
                string path = Path.Combine(basePath, type.Name + ".bytes");

                if (File.Exists(path))
                {
                    // Используем рефлексию для вызова метода LoadAndDecrypt с указанным типом
                    var method = typeof(ScriptableObjectLoader).GetMethod("LoadAndDecrypt");
                    var genericMethod = method.MakeGenericMethod(type);

                    var decryptedScriptableObject = genericMethod.Invoke(null, new object[] { path }) as ScriptableObject;

                    if (decryptedScriptableObject != null)
                    {
                        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(decryptedScriptableObject), scriptableObject);
                        Debug.Log($"Successfully decrypted and loaded {type.Name} from {path}");
                    }
                    else
                    {
                        Debug.LogError($"Failed to decrypt {type.Name}");
                    }
                }
                else
                {
                    Debug.LogError($"File not found: {path}");
                }
            }
            else
            {
                Debug.LogWarning($"ScriptableObject {scriptableObject.name} does not implement ISaveableScriptableObject.");
            }
        }
    }

    public static T LoadAndDecrypt<T>(string path) where T : ScriptableObject, ISaveableScriptableObject
    {
        byte[] encryptedData = File.ReadAllBytes(path);
        string decryptedJson = EncryptionUtility.Decrypt(encryptedData);
        T scriptableObject = ScriptableObject.CreateInstance<T>();
        JsonUtility.FromJsonOverwrite(decryptedJson, scriptableObject);
        scriptableObject.OnAfterDeserialize();
        return scriptableObject;
    }
}