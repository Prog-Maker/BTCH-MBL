using System;
using UnityEngine;
using System.IO;
using System.Linq;
using System.Collections.Generic;

public class SecureDataLoader : MonoBehaviour
{
    public const string SAVE_DIRECTORY_NAME = "EncryptedScriptables";
    private readonly string _encryptedDirectory = Path.Combine(Application.streamingAssetsPath, SAVE_DIRECTORY_NAME);

    void Start()
    {
        List<ScriptableObject> loadedScriptables = LoadAllEncryptedScriptables();
        
        // Здесь вы можете работать с загруженными ScriptableObject
        foreach (var scriptable in loadedScriptables)
        {
            Debug.Log($"Loaded {scriptable.GetType().Name} with data: {JsonUtility.ToJson(scriptable)}");
        }
    }

    private List<ScriptableObject> LoadAllEncryptedScriptables()
    {
        var loadedObjects = new List<ScriptableObject>();

        if (Directory.Exists(_encryptedDirectory))
        {
            var encryptedFiles = Directory.GetFiles(_encryptedDirectory, "*.bytes");

            foreach (var filePath in encryptedFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);

                // Используем рефлексию для загрузки ScriptableObject по имени
                var allScriptableObjectTypes = GetAllScriptableObjectTypes();
                var matchingType = allScriptableObjectTypes.FirstOrDefault(t => t.Name == fileName);

                if (matchingType != null)
                {
                    var method = typeof(ScriptableObjectLoader).GetMethod("LoadAndDecrypt");
                    var genericMethod = method.MakeGenericMethod(matchingType);

                    var loadedObject = genericMethod.Invoke(null, new object[] { filePath }) as ScriptableObject;

                    if (loadedObject != null)
                    {
                        loadedObjects.Add(loadedObject);
                    }
                }
            }
        }

        return loadedObjects;
    }

    private IEnumerable<System.Type> GetAllScriptableObjectTypes()
    {
        return from assembly in AppDomain.CurrentDomain.GetAssemblies()
               from type in assembly.GetTypes()
               where typeof(ScriptableObject).IsAssignableFrom(type) && !type.IsAbstract
               select type;
    }
}
