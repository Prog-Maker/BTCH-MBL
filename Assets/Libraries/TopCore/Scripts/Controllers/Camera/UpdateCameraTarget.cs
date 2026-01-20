using System;
using Anthill.Inject;
using UnityEngine;

namespace TopCore
{
    public class UpdateCameraTarget : MonoBehaviour
    {
        public CameraTarget[] cameraTargets;

        [Inject] private CameraController _cameraController;

        private void Awake()
        {
            AntInject.Inject(this);
            foreach (var cameraTarget in cameraTargets)
            {
                _cameraController.UpdateCameraFollow(cameraTarget.camera, cameraTarget.follow);
                _cameraController.UpdateCameraLookAt(cameraTarget.camera, cameraTarget.lookAt);
            }
        }
    }

    [Serializable]
    public class CameraTarget
    {
        public VirtualCameraName camera;
        public Transform follow;
        public Transform lookAt;
    }
}