using System.IO;
using UnityEngine;

public class UIPath : ScriptableObject
{
    public static string UI_ANIMATIONS = "UIAnimations";
    public static string RESOURCES_PATH = "Assets/Resources";
    public static string UI_ANIMATIONS_RESOURCES_PATH = Path.Combine(RESOURCES_PATH, UI_ANIMATIONS);
}