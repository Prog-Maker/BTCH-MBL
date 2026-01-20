using System.Collections.Generic;
using System.Linq;
using TopCore;
using UnityEngine;
using UnityEngine.Assertions;

[ExecuteInEditMode]
public class Settings : MonoBehaviour
{
#if UNITY_EDITOR
    public static Settings instance => FindObjectOfType<Settings>();

    public void UpdateReferences()
    {
        _references = references.ToList();
    }

#endif
    public ScriptableObject[] references;

    private static List<ScriptableObject> _references;

    #region  Unity Calls
    private void Awake()
    {
        _references = references.ToList();
    }

    private void OnEnable()
    {
        CheckAsserts();
    }
    #endregion

    public static void InitializeSettings()
    {
        foreach (var reference in _references.Where(reference => reference is not SaveableScriptable))
        {
            if (reference is IInitializable initializable)
            {
                initializable.Initialize();
            }
        }
    }

    public static T Get<T>()
    {
        if (_references == null)
        {
            return default;
        }

        foreach (var r in _references.Where(r => r.GetType() == typeof(T)))
        {
            return (T)(object)r;
        }

        return default;
    }

    public void ReplaceReference<T>(T reference)
    {
        for (int i = 0; i < _references.Count; i++)
        {
            if (_references[i].GetType() == typeof(T))
            {
                _references[i] = reference as ScriptableObject;
            }
        }

        for (int i = 0; i < references.Length; i++)
        {
            if (references[i].GetType() == typeof(T))
            {
                references[i] = reference as ScriptableObject;
            }
        }
    }

    #region Private Methods

    private void CheckAsserts()
    {
        Assert.IsNotNull(references, "references is not set!");
    }

    #endregion Private Methods
}