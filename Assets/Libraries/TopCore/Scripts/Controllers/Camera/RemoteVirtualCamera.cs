#define USE_TESTS_
using Cinemachine;
using System;
using UnityEngine;

namespace TopCore
{
    public class RemoteVirtualCamera : MonoBehaviour
    {
        public VirtualCameraName cameraName;
#if USE_TESTS
    public AbTestId remoteTestId;
#else
        public AbTestId remoteTestId => AbTestId.None;
#endif
        public RemoteCameraSettings[] cameras;
    }
}

[Serializable]
public class RemoteCameraSettings
{
#if USE_TESTS
    public string testValue;
#else
    public string testValue => string.Empty;
#endif
    public CinemachineVirtualCamera virtualCamera;
}