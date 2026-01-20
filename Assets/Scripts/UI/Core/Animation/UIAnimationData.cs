using System;
using UnityEngine;

[Serializable]
public class UIAnimationData : ScriptableObject
{
    #region Public Variables
    public UIAnimation Animation;
    public string Category;
    public string Name;

    #endregion Public Variables
    public void SetDirty(bool saveAssets)
    {
#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}