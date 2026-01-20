// ReSharper disable UnusedMember.Global
using UnityEngine;

namespace TopCore
{
    /// <summary>
    /// GyroManager v.1.0.0 | 18.01.2022
    /// Контроллер для считввания данных с гироскопа
    /// </summary>
    public class GyroManager : MonoBehaviour
    {
        #region Public Properties

        public Quaternion rotation => _rotation * _baseRotation;
        public Vector3 gravity => _gravity - _baseGravity;

        #endregion Public Properties

        #region Private Variables

        private Gyroscope _gyro;
        private Quaternion _rotation;
        private Vector3 _gravity;
        private bool _isGyroActive;

        private Quaternion _baseRotation;
        private Vector3 _baseGravity;

        #endregion Private Variables

        #region Unity Calls

        private void Awake()
        {
            Activate();
        }

        private void Update()
        {
            if (!_isGyroActive)
            {
                return;
            }

            _rotation = _gyro.attitude;
            _gravity = _gyro.gravity;
        }

        #endregion Unity Calls

        #region Public Methods

        public void ResetGyro()
        {
            if (!_isGyroActive)
            {
                return;
            }

            _gyro.enabled = false;
            _gyro.enabled = true;
            _isGyroActive = _gyro.enabled;

            _baseRotation = Quaternion.Inverse(_gyro.attitude);
            _baseGravity = _gyro.gravity;
        }

        #endregion Public Methods

        #region Private Methods

        private void Activate()
        {
            if (_isGyroActive)
            {
                return;
            }

            if (SystemInfo.supportsGyroscope)
            {
                _gyro = Input.gyro;
                _gyro.enabled = true;
                _isGyroActive = _gyro.enabled;
            }
            else
            {
                _isGyroActive = false;
            }
        }

        #endregion Private Methods
    }
}