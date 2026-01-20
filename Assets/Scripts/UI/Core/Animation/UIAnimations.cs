using System;
using System.IO;
using UnityEngine;

[Serializable]
public class UIAnimations : ScriptableObject
{
    #region Constants

    private const string FILE_NAME = "_UIAnimations";
    public const string DEFAULT_DATABASE_NAME = "Uncategorized";
    public const string DEFAULT_PRESET_NAME = "Default";

    #endregion Constants

    #region Static Properties

    private static UIAnimations s_instance;

    public static UIAnimations Instance
    {
        get
        {
            if (s_instance != null)
            {
                return s_instance;
            }

            s_instance = Resources.Load<UIAnimations>(Path.Combine(UIPath.UI_ANIMATIONS, FILE_NAME));
            if (s_instance != null)
            {
                s_instance.Initialize();
                return s_instance;
            }
#if UNITY_EDITOR
            s_instance = AssetUtils.CreateAsset<UIAnimations>(UIPath.UI_ANIMATIONS_RESOURCES_PATH, FILE_NAME);
#endif
            if (s_instance == null)
            {
                return s_instance;
            }

            s_instance.SearchForUnregisteredDatabases(true);
            s_instance.Initialize();
            return s_instance;
        }
    }

    #endregion Static Properties

    #region Public Variables

    public UIAnimationsDatabase Show;
    public UIAnimationsDatabase Hide;
    public UIAnimationsDatabase Loop;
    public UIAnimationsDatabase Punch;
    public UIAnimationsDatabase State;

    #endregion Public Variables

    #region Public Methods

    public UIAnimationDatabase CreateDatabase(AnimationType databaseType, string newPresetCategory, bool saveAssets = false)
    {
#if UNITY_EDITOR
        var database = AssetUtils.CreateAsset<UIAnimationDatabase>(Path.Combine(UIPath.UI_ANIMATIONS_RESOURCES_PATH, databaseType.ToString()), newPresetCategory,
                                                                   ".asset", false, false);
#else
                var database = CreateInstance<UIAnimationDatabase>();
#endif
        database.DatabaseName = newPresetCategory;
        database.name = database.DatabaseName;
        database.DataType = databaseType;
        database.RefreshDatabase(false);
        Get(databaseType).AddUIAnimationDatabase(database);
        SetDirty(saveAssets);
        return database;
    }

    public UIAnimationsDatabase Get(AnimationType databaseType)
    {
        // ReSharper disable once SwitchStatementMissingSomeCases
        switch (databaseType)
        {
            case AnimationType.Show: return Show;
            case AnimationType.Hide: return Hide;
            case AnimationType.Loop: return Loop;
            case AnimationType.Punch: return Punch;
            case AnimationType.State: return State;
            default: return null;
        }
    }

    public UIAnimationData Get(AnimationType databaseType, string databaseName, string animationName)
    {
        var category = Get(databaseType, databaseName);
        return category.Get(animationName);
    }

    public UIAnimationDatabase Get(AnimationType databaseType, string databaseName)
    {
        var database = Get(databaseType);
        return database.Get(databaseName);
    }

    public void Initialize()
    {
        bool needsSave = false;

        if (Show == null)
        {
            Show = new UIAnimationsDatabase(AnimationType.Show);
            needsSave = true;
        }

        if (Show.DatabaseType != AnimationType.Show)
        {
            Show.DatabaseType = AnimationType.Show;
            needsSave = true;
        }

        if (Hide == null)
        {
            Hide = new UIAnimationsDatabase(AnimationType.Hide);
            needsSave = true;
        }

        if (Hide.DatabaseType != AnimationType.Hide)
        {
            Hide.DatabaseType = AnimationType.Hide;
            needsSave = true;
        }

        if (Loop == null)
        {
            Loop = new UIAnimationsDatabase(AnimationType.Loop);
            needsSave = true;
        }

        if (Loop.DatabaseType != AnimationType.Loop)
        {
            Loop.DatabaseType = AnimationType.Loop;
            needsSave = true;
        }

        if (Punch == null)
        {
            Punch = new UIAnimationsDatabase(AnimationType.Punch);
            needsSave = true;
        }

        if (Punch.DatabaseType != AnimationType.Punch)
        {
            Punch.DatabaseType = AnimationType.Punch;
            needsSave = true;
        }

        if (State == null)
        {
            State = new UIAnimationsDatabase(AnimationType.State);
            needsSave = true;
        }

        if (State.DatabaseType != AnimationType.State)
        {
            State.DatabaseType = AnimationType.State;
            needsSave = true;
        }

        Show.Update();
        Hide.Update();
        Loop.Update();
        Punch.Update();
        State.Update();

        if (needsSave)
        {
            SetDirty(true);
        }
    }

    public void SearchForUnregisteredDatabases(bool saveAssets)
    {
        EditorUtils.DisplayProgressBar("UIAnimations", "Initializing", 0.1f);
        Initialize();
        EditorUtils.DisplayProgressBar("UIAnimations", "Searching for databases", 0.3f);

        bool foundUnregisteredDatabase = false;
        var array = Resources.LoadAll<UIAnimationDatabase>("");
        if (array == null || array.Length == 0)
        {
            EditorUtils.ClearProgressBar();
            return;
        }

        EditorUtils.DisplayProgressBar("UIAnimations", "Updating databases", 0.5f);

        foreach (var foundDatabase in array)
        {
            var database = Get(foundDatabase.DataType);
            if (database == null)
            {
                continue;
            }

            if (database.Contains(foundDatabase))
            {
                continue;
            }

            database.AddUIAnimationDatabase(foundDatabase);
            foundUnregisteredDatabase = true;
        }

        if (!foundUnregisteredDatabase)
        {
            EditorUtils.ClearProgressBar();
            return;
        }

        EditorUtils.DisplayProgressBar("UIAnimations", "Update Show", 0.6f);
        Show.Update();
        EditorUtils.DisplayProgressBar("UIAnimations", "Update Hide", 0.6f);
        Hide.Update();
        EditorUtils.DisplayProgressBar("UIAnimations", "Update Loop", 0.7f);
        Loop.Update();
        EditorUtils.DisplayProgressBar("UIAnimations", "Update Punch", 0.8f);
        Punch.Update();
        EditorUtils.DisplayProgressBar("UIAnimations", "Update State", 0.9f);
        State.Update();
        EditorUtils.DisplayProgressBar("UIAnimations", "Saving database", 1f);
        SetDirty(saveAssets);
        EditorUtils.ClearProgressBar();
    }

    public void SetDirty(bool saveAssets)
    {
        EditorUtils.SetDirty(this, saveAssets);
    }

    #endregion Public Methods

    #region Static Methods

    public static UIAnimation LoadPreset(AnimationType animationType, string presetCategory, string presetName)
    {
        var data = Instance.Get(animationType, presetCategory, presetName);
        return data == null ? null : data.Animation.Copy();
    }

    #endregion Static Methods
}