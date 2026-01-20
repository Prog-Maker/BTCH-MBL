using System;
using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;

public class MassEncryptorEditor : EditorWindow
{
    [MenuItem("Tools/Secure Scriptable/Mass Encrypt ScriptableObjects")]
    public static void ShowWindow()
    {
        GetWindow<MassEncryptorEditor>("Mass Encrypt ScriptableObjects");
    }

    void OnGUI()
    {
        if (GUILayout.Button("Encrypt All ScriptableObjects"))
        {
            EncryptAllScriptableObjects();
        }
    }

    void EncryptAllScriptableObjects()
    {
        var saveableObjects = AssetDatabase.FindAssets("t:ScriptableObject")
                                           .Select(guid => AssetDatabase.LoadAssetAtPath<ScriptableObject>(AssetDatabase.GUIDToAssetPath(guid)))
                                           .Where(so => so is ISaveableScriptableObject)
                                           .Cast<ISaveableScriptableObject>();

        foreach (var saveableObject in saveableObjects)
        {
            // Определение типа ScriptableObject
            System.Type type = saveableObject.GetType();

            // Построение метода для вызова EncryptAndSave с типом
            var method = typeof(ScriptableObjectEncryptor).GetMethod("EncryptAndSave");
            if (method == null)
            {
                throw new NullReferenceException($"Method EncryptAndSave not found in ScriptableObjectEncryptor");
            }
            var genericMethod = method.MakeGenericMethod(type);

            string path = Path.Combine(Application.streamingAssetsPath, SecureDataLoader.SAVE_DIRECTORY_NAME, type.Name + ".bytes");

            Directory.CreateDirectory(Path.GetDirectoryName(path) ?? string.Empty);

            // Вызов универсального метода с использованием рефлексии
            genericMethod.Invoke(null, new object[] { saveableObject, path });
            Debug.Log("Encrypted and saved: " + path);
        }

        AssetDatabase.Refresh();
    }
}