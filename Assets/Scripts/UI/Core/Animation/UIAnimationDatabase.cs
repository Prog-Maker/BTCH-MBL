using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

[Serializable]
public class UIAnimationDatabase : ScriptableObject
{
    #region Static Properties

    #endregion Static Properties

    #region Public Variables
    public List<string> AnimationNames = new List<string>();
    public List<UIAnimationData> Database = new List<UIAnimationData>();
    public string DatabaseName;
    public AnimationType DataType;

    #endregion Public Variables

    #region Public Methods
    public bool Add(UIAnimation animation, string animationName, bool saveAssets = true)
    {
        animationName = animationName.Trim();
        if (Contains(animationName))
        {
            return false;
        }

        var data = CreateInstance<UIAnimationData>();
        data.Category = DatabaseName;
        data.Name = animationName;
        data.name = data.Name;
        data.Animation = animation;
        Database.Add(data);
        AddObjectToAsset(data);
        data.SetDirty(false);
        RefreshDatabase(false);
        SetDirty(saveAssets);
        return true;
    }

    public UIAnimationData AddDefaultData(bool saveAssets)
    {
        if (Contains(UIAnimations.DEFAULT_PRESET_NAME))
        {
            return Get(UIAnimations.DEFAULT_PRESET_NAME);
        }

        var data = CreateInstance<UIAnimationData>();
        data.Category = DatabaseName;
        data.Name = UIAnimations.DEFAULT_PRESET_NAME;
        data.name = data.Name;
        data.Animation = new UIAnimation(DataType);
        AddObjectToAsset(data);
        data.SetDirty(false);
        SetDirty(saveAssets);

        return data;
    }

    public bool Contains(string animationName)
    {
        return Contains(Get(animationName));
    }

    public bool Contains(UIAnimationData data)
    {
        return data != null && Database.Contains(data);
    }

    public void CreatePreset(string newPresetName, UIAnimation animation, bool saveAssets = true)
    {
        Add(animation.Copy(), newPresetName, saveAssets);
    }

    public bool Delete(string animationName, bool saveAssets)
    {
        return Delete(Get(animationName), saveAssets);
    }

    public bool Delete(UIAnimationData data, bool saveAssets)
    {
        if (data == null)
        {
            return false;
        }

        if (!Database.Contains(data))
        {
            return false;
        }

        Database.Remove(data);
        DestroyImmediate(data, true);
        RefreshDatabase(false);
        SetDirty(saveAssets);
        return true;
    }

    public UIAnimationData Get(string animationName)
    {
        return Database.FirstOrDefault(data => data.Name.Equals(animationName));
    }

    public void RefreshDatabase(bool saveAssets)
    {
        RemoveNullEntries(false);
        RenameAssetFileNamesToReflectAnimationNames();
        Sort(false);

        if (DatabaseName.Equals(UIAnimations.DEFAULT_DATABASE_NAME))
        {
            var defaultData = AddDefaultData(true);
            Database.Remove(defaultData);
            Database.Insert(0, defaultData);
        }

        UpdateAnimationNames(saveAssets);
    }
    public void RemoveNullEntries(bool saveAssets)
    {
        Database = Database.Where(data => data != null).ToList();
        SetDirty(saveAssets);
    }

    public void SetDirty(bool saveAssets)
    {
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    public void Sort(bool saveAssets)
    {
        Database = Database.OrderBy(data => data.Name).ToList();
        SetDirty(saveAssets);
    }

    public void UndoRecord(string undoMessage)
    {
#if UNITY_EDITOR
        UnityEditor.Undo.RecordObject(this, undoMessage);
#endif
    }

    private void UpdateAnimationNames(bool saveAssets)
    {
        AnimationNames ??= new List<string>();

        AnimationNames.Clear();
        foreach (var data in Database)
        {
            AnimationNames.Add(data.Name);
        }

        SetDirty(saveAssets);
    }

    #endregion Public Methods

    #region Private Methods

    private void AddObjectToAsset(Object objectToAdd)
    {
#if UNITY_EDITOR

        if (objectToAdd == null)
        {
            return;
        }

        if (!UnityEditor.EditorUtility.IsPersistent(objectToAdd))
        {
            UnityEditor.AssetDatabase.AddObjectToAsset(objectToAdd, this);
        }
#endif

    }

    private void Rename(string oldAnimationName, string newAnimationName)
    {
        var data = Get(oldAnimationName);
        if (data == null)
        {
            return;
        }

        newAnimationName = newAnimationName.Trim();
        if (Contains(newAnimationName))
        {
            return;
        }
#if UNITY_EDITOR
        UnityEditor.Undo.RecordObjects(new Object[] { data, this }, "Rename");
#endif

        data.Name = newAnimationName;
        data.name = data.Name;
        data.SetDirty(false);
        SetDirty(false);
        UpdateAnimationNames(true);
    }

    private void RenameAssetFileNamesToReflectAnimationNames()
    {
        bool assetRenamed = false;
        foreach (var data in Database.Where(data => data != null && !data.name.Equals(data.Name)))
        {
            data.name = data.Name;
            data.SetDirty(false);
            assetRenamed = true;
        }

        if (assetRenamed)
        {
            SetDirty(true);
        }
    }

    #endregion Private Methods
}