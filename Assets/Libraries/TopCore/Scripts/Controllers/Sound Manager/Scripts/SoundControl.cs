using Anthill.Inject;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.Audio
{
    public class SoundControl : MonoBehaviour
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
                _toggle.onValueChanged.AddListener(ToggleSound);
                _toggle.SetIsOnWithoutNotify(_soundManager.soundEnabled);
            }

            _slider = GetComponent<Slider>();
            if (_slider == null)
            {
                return;
            }

            _slider.onValueChanged.AddListener(ChangeSoundVolume);
            _slider.SetValueWithoutNotify(_soundManager.soundVolume);
        }

        private void ToggleSound(bool value)
        {
            _soundManager.soundEnabled = value;
        }

        private void ChangeSoundVolume(float value)
        {
            _soundManager.soundVolume = value;
        }
    }
}