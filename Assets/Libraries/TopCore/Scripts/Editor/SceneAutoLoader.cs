using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TopCore
{
    /// <summary>
    ///     Scene auto loader.
    /// </summary>
    /// <description>
    ///     This class adds a File > Scene Autoload menu containing options to select
    ///     a "master scene" enable it to be auto-loaded when the user presses play
    ///     in the editor. When enabled, the selected scene will be loaded on play,
    ///     then the original scene will be reloaded on stop.
    ///     Based on an idea on this thread:
    ///     http://forum.unity3d.com/threads/157502-Executing-first-scene-in-build-settings-when-pressing-play-button-in-editor
    /// </description>
    [InitializeOnLoad]
    public static class SceneAutoLoader
    {
        // Properties are remembered as editor preferences.
        private const string C_EDITOR_PREF_LOAD_MASTER_ON_PLAY = ".SceneAutoLoader.LoadMasterOnPlay";
        private const string C_EDITOR_PREF_MASTER_SCENE = ".SceneAutoLoader.MasterScene";
        private const string C_EDITOR_PREF_PREVIOUS_SCENE = ".SceneAutoLoader.PreviousScene";

        // Static constructor binds a playmode-changed callback.
        // [InitializeOnLoad] above makes sure this gets executed.
        static SceneAutoLoader()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        // Menu items to select the "master" scene and control whether or not to load it.
        [MenuItem("Tools/Scene Autoload/Select Master Scene...")]
        public static void SelectMasterScene()
        {
            string scene = EditorUtility.OpenFilePanel("Select Master Scene", Application.dataPath, "unity");
            scene = scene.Replace(Application.dataPath, "Assets"); //project relative instead of absolute path
            if (string.IsNullOrEmpty(scene))
            {
                return;
            }

            masterScene = scene;
            loadMasterOnPlay = true;
        }

        [MenuItem("Tools/Scene Autoload/Load Master On Play")]
        private static void EnableLoadMasterOnPlay()
        {
            loadMasterOnPlay = true;
        }

        [MenuItem("Tools/Scene Autoload/Don't Load Master On Play", true)]
        private static bool ShowDontLoadMasterOnPlay()
        {
            return loadMasterOnPlay;
        }

        [MenuItem("Tools/Scene Autoload/Don't Load Master On Play")]
        public static void DisableLoadMasterOnPlay()
        {
            loadMasterOnPlay = false;
        }

        //Gemini
        public static void LoadMasterOnPlayCheckMenu()
        {
            if (string.IsNullOrEmpty(masterScene))
            {
                SelectMasterScene();
            }
            else
            {
                loadMasterOnPlay = !loadMasterOnPlay;
            }

            ShowNotifyOrLog(loadMasterOnPlay ? $"Play from scene {masterScene}" : "Play from current scene");
        }

        private static void ShowNotifyOrLog(string msg)
        {
            if (Resources.FindObjectsOfTypeAll<SceneView>().Length > 0)
            {
                EditorWindow.GetWindow<SceneView>().ShowNotification(new GUIContent(msg));
            }
            else
            {
                Debug.Log(msg); // When there's no scene view opened, we just print a log
            }
        }

        // Play mode change callback handles the scene load/reload.
        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (!loadMasterOnPlay)
            {
                return;
            }

            if (!EditorApplication.isPlaying && EditorApplication.isPlayingOrWillChangePlaymode)
            {
                // User pressed play -- autoload master scene.
                previousScene = SceneManager.GetActiveScene().path;
                if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                {
                    try
                    {
                        EditorSceneManager.OpenScene(masterScene);
                    }
                    catch
                    {
                        Debug.LogError($"error: scene not found: {masterScene}");
                        EditorApplication.isPlaying = false;
                    }
                }
                else
                {
                    // User cancelled the save operation -- cancel play as well.
                    EditorApplication.isPlaying = false;
                }
            }

            // isPlaying check required because cannot OpenScene while playing
            if (!EditorApplication.isPlaying && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                // User pressed stop -- reload previous scene.
                try
                {
                    EditorSceneManager.OpenScene(previousScene);
                }
                catch
                {
                    Debug.LogError($"error: scene not found: {previousScene}");
                }
            }
        }

        public static bool loadMasterOnPlay
        {
            get => EditorPrefs.GetBool(Application.productName + C_EDITOR_PREF_LOAD_MASTER_ON_PLAY, false);
            set => EditorPrefs.SetBool(Application.productName + C_EDITOR_PREF_LOAD_MASTER_ON_PLAY, value);
        }

        public static string masterScene
        {
            get => EditorPrefs.GetString(Application.productName + C_EDITOR_PREF_MASTER_SCENE, "");
            set => EditorPrefs.SetString(Application.productName + C_EDITOR_PREF_MASTER_SCENE, value);
        }

        private static string previousScene
        {
            get => EditorPrefs.GetString(Application.productName + C_EDITOR_PREF_PREVIOUS_SCENE, SceneManager.GetActiveScene().path);
            set => EditorPrefs.SetString(Application.productName + C_EDITOR_PREF_PREVIOUS_SCENE, value);
        }
    }
}