using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TopCore
{
    public class BuildVersionProcessor : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            ADebug.Log($"BuildVersionProcessor.OnPreprocessBuild for target {report.summary.platform} at path {report.summary.outputPath}");
            var so = Resources.Load<BuildVersion>("TopCore/BuildVersion");
#if UNITY_ANDROID
            PlayerSettings.Android.bundleVersionCode++;
            so.value = PlayerSettings.Android.bundleVersionCode.ToString();
#endif
            EditorUtility.SetDirty(so);
            AssetDatabase.SaveAssets();
        }
    }
}