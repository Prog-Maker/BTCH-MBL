using UnityEngine;

namespace StandaloneHumster
{
    public static class HamsterDebug
    {
        public static void Log(string message)
        {
#if DEVELOPMENT_BUILD || UNITY_EDITOR
            
            Debug.Log($"<color=#FFFF00>[Hamster]</color> {message}");
#endif
        }
    }
}