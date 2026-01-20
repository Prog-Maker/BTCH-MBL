#if !UNITY_WEBGL
using Firebase;
using Firebase.Extensions;
#endif
using UnityEngine;

namespace StandaloneHumster
{
    public class FirebaseInit : MonoBehaviour
    {
#if !UNITY_WEBGL
        public FirebaseApp app { get; private set; }
        private void Start()
        {
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                var dependencyStatus = task.Result;
                if (dependencyStatus == DependencyStatus.Available)
                {
                    // Create and hold a reference to your FirebaseApp,
                    // where app is a Firebase.FirebaseApp property of your application class.
                    app = FirebaseApp.DefaultInstance;

                    // Set a flag here to indicate whether Firebase is ready to use by your app.
                }
                else
                {
                    Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
                    // Firebase Unity SDK is not safe to use here.
                }
            });
        }
#endif
    }
}