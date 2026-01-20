using Anthill.Inject;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.Audio
{
    public class MusicControl : MonoBehaviour
    {
        private Toggle _toggle;
        private Slider _slider;

#if SOUNDMANAGER_SINGLETON
        private SoundManager soundManager = SoundManager.Instance;
#else
        [Inject] protected SoundManager _soundManager;
#endif

        private void Awake()
        {
            AntInject.Inject(this);
            Initialize();
        }

        private void Initialize()
        {
            _toggle = GetComponent<Toggle>();
            if (_toggle != null)
            {
                _toggle.onValueChanged.AddListener(ToggleMusic);
                _toggle.SetIsOnWithoutNotify(_soundManager.musicEnabled);
            }

            _slider = GetComponent<Slider>();
            if (_slider != null)
            {
                _slider.onValueChanged.AddListener(ChangeMusicVolume);
                _slider.SetValueWithoutNotify(_soundManager.musicVolume);
            }
        }

        private void ToggleMusic(bool value)
        {
            _soundManager.musicEnabled = value;
        }

        private void ChangeMusicVolume(float value)
        {
            _soundManager.musicVolume = value;
        }
    }
}