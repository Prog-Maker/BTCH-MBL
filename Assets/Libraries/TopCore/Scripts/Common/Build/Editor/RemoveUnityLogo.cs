using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ImpostorLegends
{
    public class RemoveUnityLogo : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0; // Set this accordingly

        public void OnPreprocessBuild(BuildReport report)
        {
            if (Application.HasProLicense())
            {
                Debug.Log("UNITY IS PRO!\n Deactivating SplashScreen");
                //PlayerSettings.SplashScreen.show = false;
                PlayerSettings.SplashScreen.showUnityLogo = false;
                PlayerSettings.SplashScreen.show = false;
            }
            else
            {
                Debug.Log("Unity is not pro :(");
            }
        }
    }
}