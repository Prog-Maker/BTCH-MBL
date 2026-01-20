using UnityEngine;
using UnityEngine.SceneManagement;

namespace StandaloneHumster
{
    [CreateAssetMenu(menuName = "Data/Game/Settings/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        public static bool debugRankUp;
        public static bool logEnergyGeneration;
        public Color greenColor = Color.green;  
        public Color redColor = Color.red;
        public float secondsToFastProgressBar = 0.5f;

        public static bool IsLogConsoleActive()
        {
            return SceneManager.sceneCountInBuildSettings > 2;
        }
    }
}   