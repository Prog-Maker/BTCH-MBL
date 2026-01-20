using System.Collections;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [RequireComponent(typeof(AdButton))]
    public class AdButtonState : MonoBehaviour
    {
        private const float CHECK_INTERVAL = 0.1f;
#if UNITY_EDITOR
        public bool debugPreloaderShow;
        [ShowIf(nameof(debugPreloaderShow))] public float debugPreloaderShowDuration;
#endif
        private AdButton _adButton;
        private bool? _active;

        private void Awake()
        {
            _adButton = GetComponent<AdButton>();
        }

        private void OnEnable()
        {
            _active = null;
            if (StartDebugPreloader())
            {
                return;
            }

            RunCheckState();
        }

        private void OnDisable()
        {
            if (_active == false)
            {
                return;
            }

            _adButton.SetAdDisabled();
        }

        private bool StartDebugPreloader()
        {
#if UNITY_EDITOR
            if (!debugPreloaderShow)
            {
                return false;
            }

            _active = true;
            _adButton.SetAdReady(false, true);
            if (!gameObject.activeInHierarchy)
            {
                return false;
            }
            StartCoroutine(RunCheckStateAfterDelay());
            return true;
#else
            return false;
#endif
        }
#if UNITY_EDITOR
        private IEnumerator RunCheckStateAfterDelay()
        {
            yield return new WaitForSeconds(debugPreloaderShowDuration);
            RunCheckState();
        }
#endif
        private void RunCheckState()
        {
            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            CheckState();
            if (!AdWrapper.isAdRemoved)
            {
                StopAllCoroutines();
                StartCoroutine(CheckStateCoroutine());
            }
        }

        private void CheckState()
        {
            if (AdWrapper.isAdRemoved)
            {
                _adButton.SetAdDisabled();
                enabled = false;
                return;
            }

            if (!IsAdReady())
            {
                if (_active == true)
                {
                    return;
                }

                _active = true;
                _adButton.SetAdReady(false, false);
            }
            else
            {
                if (_active == false)
                {
                    return;
                }

                bool instantShow = _active == null;
                _active = false;
                _adButton.SetAdReady(true, instantShow);
            }
        }

        private IEnumerator CheckStateCoroutine()
        {
            while (_active == true)
            {
                yield return new WaitForSeconds(CHECK_INTERVAL);
                CheckState();
            }
        }

        private bool IsAdReady()
        {
            return AdWrapper.IsReady() && AdWrapper.rewarded.IsReady;
        }
    }
}