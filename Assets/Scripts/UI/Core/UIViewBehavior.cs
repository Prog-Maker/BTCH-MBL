using NaughtyAttributes;
using System;
using System.Linq;

[Serializable]
public class UIViewBehavior
{
    #region Constants

    public const bool DEFAULT_INSTANT_ANIMATION = false;
    public const bool DEFAULT_LOAD_SELECTED_PRESET_AT_RUNTIME = false;
    public const bool DEFAULT_AUTO_START_LOOP_ANIMATION = true;

    #endregion Constants

    #region Events

    public event Action OnFinished;
    public event Action OnStart;

    #endregion Events

    #region Static Properties

    public static string DefaultPresetCategory => UIAnimations.DEFAULT_DATABASE_NAME;
    public static string DefaultPresetName => UIAnimations.DEFAULT_PRESET_NAME;

    #endregion Static Properties

    #region Public Variables

    [Dropdown("GetPresetCategories")]
    [AllowNesting]
    public string PresetCategory = DefaultPresetCategory;

    [Dropdown("GetPresetNames")]
    [AllowNesting]
    public string PresetName = DefaultPresetName;

    public bool InstantAnimation = DEFAULT_INSTANT_ANIMATION;

    public bool showDetailInfo;


    [ShowIf("showDetailInfo")]
    [AllowNesting]
    public UIAnimation Animation;

    [ShowIf("showDetailInfo")]
    [AllowNesting]
    public bool AutoStartLoopAnimation = DEFAULT_AUTO_START_LOOP_ANIMATION;

    [ShowIf("showDetailInfo")]
    [AllowNesting]
    public bool LoadSelectedPresetAtRuntime = DEFAULT_LOAD_SELECTED_PRESET_AT_RUNTIME;



    #endregion Public Variables

    #region Constructors

    public UIViewBehavior(AnimationType animationType)
    {
        Reset(animationType);
    }

    #endregion Constructors

    #region Public Methods

    public void CallOnStartEvent()
    {
        OnStart?.Invoke();
    }

    public void CallOnFinishedEvent()
    {
        OnFinished?.Invoke();
    }

    [Button]
    public void LoadPreset()
    {
        LoadPreset(PresetCategory, PresetName);
    }

    public void LoadPreset(string presetCategory, string presetName)
    {
        var data = UIAnimations.Instance.Get(Animation.AnimationType, presetCategory, presetName);
        if (data == null)
        {
            return;
        }

        Animation = data.Animation.Copy();
    }

    public void Reset(AnimationType animationType)
    {
        AutoStartLoopAnimation = DEFAULT_AUTO_START_LOOP_ANIMATION;
        LoadSelectedPresetAtRuntime = DEFAULT_LOAD_SELECTED_PRESET_AT_RUNTIME;
        PresetCategory = DefaultPresetCategory;
        PresetName = DefaultPresetName;
        Animation = new UIAnimation(animationType);
        OnStart = null;
        OnFinished = null;
    }

    #endregion Public Methods

    #region Private Methods

    private string[] GetPresetCategories()
    {
        var database = UIAnimations.Instance.Get(Animation.AnimationType);
        return database == null ? new string[0] : database.DatabaseNames.ToArray();
    }

    private string[] GetPresetNames()
    {
        var databases = UIAnimations.Instance.Get(Animation.AnimationType);
        var database = databases.Databases.FirstOrDefault(d => d.DatabaseName == PresetCategory);
        return database == null ? new string[0] : database.AnimationNames.ToArray();
    }

    #endregion Private Methods
}

public enum UIViewBehaviorType
{
    Unknown,
    Show,
    Hide,
    Loop
}