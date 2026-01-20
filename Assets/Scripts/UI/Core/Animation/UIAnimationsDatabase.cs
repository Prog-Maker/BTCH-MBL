using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR

using UnityEditor;

#endif

[Serializable]
public class UIAnimationsDatabase
{
    #region Public Variables

    public List<string> DatabaseNames;
    public AnimationType DatabaseType;
    public List<UIAnimationDatabase> Databases;

    #endregion Public Variables

    #region Constructors

    public UIAnimationsDatabase(AnimationType animationType)
    {
        DatabaseType = animationType;
        Databases = new List<UIAnimationDatabase>();
        DatabaseNames = new List<string>();
    }

    #endregion Constructors

    #region Public Methods

    public bool AddUIAnimationDatabase(UIAnimationDatabase database)
    {
        if (database == null || database.DataType != DatabaseType || Contains(database))
        {
            return false;
        }

        Databases.Add(database);
        return true;
    }

    public bool Contains(string databaseName)
    {
        return Get(databaseName) != null;
    }

    public bool Contains(UIAnimationDatabase database)
    {
        return database != null && Databases.Contains(database);
    }

    public UIAnimationDatabase Get(string databaseName)
    {
        return Databases.FirstOrDefault(database => database.DatabaseName.Equals(databaseName));
    }

    public void Update()
    {
        AddUnreferencedPresets();
        RemoveEmptyDatabases();
        AddTheDefaultUIAnimationDatabase();
        RenameAssetFileNamesToReflectDatabaseNames();
        Sort();
        UpdateDatabaseNames();
        UpdateDatabases();
    }

    #endregion Public Methods

    #region Private Methods

    private void AddTheDefaultUIAnimationDatabase()
    {
        if (Contains(UIAnimations.DEFAULT_DATABASE_NAME))
        {
            return;
        }

#if UNITY_EDITOR
        var asset = AssetDatabase.LoadAssetAtPath<UIAnimationDatabase>(Path.Combine(Path.Combine(UIPath.UI_ANIMATIONS_RESOURCES_PATH, DatabaseType.ToString()), UIAnimations.DEFAULT_DATABASE_NAME + ".asset"));
        if (asset != null)
        {
            Databases.Add(asset);
            UpdateDatabaseNames();
            return;
        }

        var database = AssetUtils.CreateAsset<UIAnimationDatabase>(Path.Combine(UIPath.UI_ANIMATIONS_RESOURCES_PATH, DatabaseType.ToString()), UIAnimations.DEFAULT_DATABASE_NAME);
#else
            UIAnimationDatabase database = ScriptableObject.CreateInstance<UIAnimationDatabase>();
#endif
        if (database == null)
        {
            return;
        }

        database.DatabaseName = UIAnimations.DEFAULT_DATABASE_NAME;
        database.name = database.DatabaseName;
        database.DataType = DatabaseType;
        database.RefreshDatabase(false);
        Databases.Add(database);
    }

    private void AddUnreferencedPresets()
    {
#if UNITY_EDITOR
        bool saveAssets = false;
        Databases ??= new List<UIAnimationDatabase>();

        foreach (var database in Databases)
        {
            var objects = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(database));
            if (objects == null)
            {
                return;
            }

            var foundData = objects.OfType<UIAnimationData>().ToList();
            bool databaseUpdated = false;
            foreach (var data in foundData.Where(data => !database.Contains(data)))
            {
                database.Database.Add(data);
                databaseUpdated = true;
            }

            if (!databaseUpdated)
            {
                continue;
            }

            database.SetDirty(false);
            saveAssets = true;
        }

        if (!saveAssets)
        {
            return;
        }

        UpdateDatabaseNames();
#if UNITY_EDITOR
        AssetDatabase.SaveAssets();
#endif
#endif
    }

    private void RenameAssetFileNamesToReflectDatabaseNames()
    {
        foreach (var database in Databases.Where(database => database != null && !database.name.Equals(database.DatabaseName)))
        {
            database.name = database.DatabaseName;
            database.SetDirty(true);
        }
    }

    private void RemoveEmptyDatabases()
    {
        for (int i = Databases.Count - 1; i >= 0; i--)
        {
            var database = Databases[i];

            if (database == null)
            {
                Databases.RemoveAt(i);
                continue;
            }

            if (database != null && database.Database.Count > 0)
            {
                continue;
            }
#if UNITY_EDITOR
            AssetDatabase.MoveAssetToTrash(AssetDatabase.GetAssetPath(database));
#endif
            Databases.RemoveAt(i);
        }
    }

    private void Sort()
    { Databases = Databases.OrderBy(database => database.DatabaseName).ToList(); }

    private void UpdateDatabaseNames()
    {
        DatabaseNames ??= new List<string>();

        DatabaseNames.Clear();
        foreach (var database in Databases)
        {
            DatabaseNames.Add(database.DatabaseName);
        }
    }

    private void UpdateDatabases()
    {
        foreach (var database in Databases)
        {
            database.RefreshDatabase(false);
        }
    }

    #endregion Private Methods
}