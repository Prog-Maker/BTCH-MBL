using System.Linq;
using Cinemachine;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     Camera Controller v.1.5.0 | 23.01.2024
    ///     Обертка над Cinemachine для удобного управления камерами
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        public Camera mainCamera;
        public Camera uiCamera;

        public VirtualCameraName activeCameraName { get; private set; }
        public CinemachineVirtualCamera activeCamera { get; private set; }

        private RemoteVirtualCamera[] _remoteVirtualCameras;

        #region Unity Calls

        private void Awake()
        {
            _remoteVirtualCameras = GetComponentsInChildren<RemoteVirtualCamera>();
            foreach (var remoteVirtualCamera in _remoteVirtualCameras)
            {
                foreach (var cam in remoteVirtualCamera.cameras)
                {
                    cam.virtualCamera.gameObject.SetActive(false);
                }
            }
        }

        #endregion Unity Calls

        #region Public Methods

        public void SwitchCamera(VirtualCameraName virtualCameraName)
        {
            CinemachineVirtualCamera newCamera = null;

            foreach (var remoteCamera in _remoteVirtualCameras)
            {
                if (remoteCamera.cameraName != virtualCameraName)
                {
                    continue;
                }

                var remoteCameraSettings =
                    remoteCamera.cameras.FirstOrDefault(c => remoteCamera.remoteTestId == AbTestId.None ||
                                                             RemoteUtils.Assert(remoteCamera.remoteTestId, c.testValue));
                if (remoteCameraSettings == null)
                {
                    Debug.LogError($"Can't find remote settings form camera {remoteCamera.cameraName} remoteTestId = {remoteCamera.remoteTestId}");
                    continue;
                }

                newCamera = remoteCameraSettings.virtualCamera;
                newCamera.gameObject.SetActive(true);
                activeCameraName = virtualCameraName;
                activeCamera = newCamera;
            }

            foreach (var remoteCamera in _remoteVirtualCameras)
            {
                foreach (var vCamera in remoteCamera.cameras)
                {
                    if (vCamera.virtualCamera != newCamera)
                    {
                        vCamera.virtualCamera.gameObject.SetActive(false);
                    }
                }
            }
        }

        public void UpdateCameraFollow(VirtualCameraName virtualCameraName, Transform target)
        {
            UpdateCameraFollow(new[] { virtualCameraName }, target);
        }

        public void UpdateCameraFollow(VirtualCameraName[] virtualCameraNames, Transform target)
        {
            foreach (var virtualCameraName in virtualCameraNames)
            {
                var vCamera = GetVirtualCamera(virtualCameraName);
                if (vCamera != null)
                {
                    SetCameraFollow(vCamera, target);
                }
            }
        }

        public void UpdateCameraLookAt(VirtualCameraName virtualCameraName, Transform target)
        {
            UpdateCameraLookAt(new[] { virtualCameraName }, target);
        }

        public void UpdateCameraLookAt(VirtualCameraName[] virtualCameraNames, Transform target)
        {
            foreach (var virtualCameraName in virtualCameraNames)
            {
                var vCamera = GetVirtualCamera(virtualCameraName);
                if (vCamera != null)
                {
                    SetCameraLookAt(vCamera, target);
                }
            }
        }

        public CinemachineVirtualCamera GetVirtualCamera(VirtualCameraName virtualCameraName)
        {
            var remoteCamera = _remoteVirtualCameras.FirstOrDefault(c => c.cameraName == virtualCameraName);
            return remoteCamera != null
                       ? remoteCamera.cameras.FirstOrDefault(c => remoteCamera.remoteTestId == AbTestId.None ||
                                                                  RemoteUtils.Assert(remoteCamera.remoteTestId, c.testValue))?.virtualCamera
                       : null;
        }

        #endregion Public Methods

        #region Private Methods

        private void SetCameraFollow(CinemachineVirtualCameraBase vCamera, Transform target)
        {
            if (vCamera == null)
            {
                return;
            }

            vCamera.Follow = target;
        }

        private void SetCameraLookAt(CinemachineVirtualCameraBase vCamera, Transform target)
        {
            if (vCamera == null)
            {
                return;
            }

            vCamera.LookAt = target;
        }

        #endregion Private Methods
    }
}