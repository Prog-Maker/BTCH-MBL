using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     FindMissingScripts v.1.0.0 | 01.01.2023
    ///     Ищет в проекте префабы в которых есть удаленные скрипты.
    /// </summary>
    public class FindMissingScripts : MonoBehaviour
    {
        [MenuItem("Tools/Utils/Find missing scripts in project")]
        public static void FindMissingScriptsExecute()
        {
            string[] prefabPaths = AssetDatabase.GetAllAssetPaths().Where(p => p.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)).ToArray();
            foreach (string path in prefabPaths)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach (var component in prefab.GetComponentsInChildren<Component>()) 
                {
                    if (component == null)
                    {
                        Debug.LogWarning($"Prefab found with missing script path = {path} prefab = {prefab}");
                    }
                }
            }
            Debug.Log($"Search missing scripts complete");
        }
    }
}