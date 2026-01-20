using UnityEngine;

public static class EditorUtils
{
    /// <summary> Displays a modal dialog </summary>
    /// <param name="title"> The title of the message box </param>
    /// <param name="message"> The text of the message </param>
    /// <param name="ok"> Label displayed on the OK dialog button </param>
    public static bool DisplayDialog(string title, string message, string ok)
    {
#if UNITY_EDITOR
        return UnityEditor.EditorUtility.DisplayDialog(title, message, ok);
#else
            return false;
#endif
    }

    /// <summary> Displays a modal dialog </summary>
    /// <param name="title"> The title of the message box </param>
    /// <param name="message"> The text of the message </param>
    /// <param name="ok"> Label displayed on the OK dialog button </param>
    /// <param name="cancel"> Label displayed on the Cancel dialog button </param>
    public static bool DisplayDialog(string title, string message, string ok, string cancel)
    {
#if UNITY_EDITOR
        return UnityEditor.EditorUtility.DisplayDialog(title, message, ok, cancel);
#else
            return false;
#endif
    }

    /// <summary> Displays or updates a progress bar </summary>
    /// <param name="title"> Bar title </param>
    /// <param name="info"> Bar info </param>
    /// <param name="progress"> Bar progress from 0 to 1 </param>
    public static void DisplayProgressBar(string title, string info, float progress)
    {
#if UNITY_EDITOR
        UnityEditor.EditorUtility.DisplayProgressBar(title, info, progress);
#endif
    }

    /// <summary> Displays or updates a progress bar that has a cancel button </summary>
    /// <param name="title"> Bar title </param>
    /// <param name="info"> Bar info </param>
    /// <param name="progress"> Bar progress from 0 to 1 </param>
    public static bool DisplayCancelableProgressBar(string title, string info, float progress)
    {
#if UNITY_EDITOR
        return UnityEditor.EditorUtility.DisplayCancelableProgressBar(title, info, progress);
#else
            return false;
#endif
    }

    /// <summary> Removes progress bar </summary>
    public static void ClearProgressBar()
    {
#if UNITY_EDITOR
        UnityEditor.EditorUtility.ClearProgressBar();
#endif
    }

    public static void SaveAssets()
    {
#if UNITY_EDITOR
        //DoozySettings.Instance.AssetDatabaseSaveAssetsNeeded = false;
        UnityEditor.AssetDatabase.SaveAssets();
#endif
    }

    /// <summary> [Editor Only] Marks target object as dirty. (Only suitable for non-scene objects) </summary>
    /// <param name="target"> The object to mark as dirty </param>
    public static void SetDirty(Object target)
    {
        if (target == null)
        {
            return;
        }
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(target);
        //DoozySettings.Instance.AssetDatabaseSaveAssetsNeeded = true;
#endif
    }

    
    /// <summary> [Editor Only] Marks target object as dirty. (Only suitable for non-scene objects) </summary>
    /// <param name="target"> The object to mark as dirty </param>
    /// <param name="saveAssets"> Write all unsaved asset changes to disk? </param>
    public static void SetDirty(Object target, bool saveAssets)
    {
        if (target == null)
        {
            return;
        }

        SetDirty(target);
        if (saveAssets)
        {
            SaveAssets();
        }
        else
        {
            //DoozySettings.Instance.AssetDatabaseSaveAssetsNeeded = true;
        }
    }

}