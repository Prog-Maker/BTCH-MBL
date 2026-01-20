using DG.Tweening;
using TopCore;
using TopCore.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class HighlightButton : MonoBehaviour
    {
        public float checkInterval;
        public TweenSettings scaleTween;
        public int activateRank;

        private Button _button;
        private bool _interactable;
        private HamsterController _hamsterController;

        private void Awake()
        {
            _hamsterController = Menu.Get<HamsterController>();
        }

        private void Start()
        {
            if (!CheckConditions())
            {
                Debug.Log($"HighlightButton: Destroy Start");
                Destroy(this);
                return;
            }

            _button = GetComponent<Button>();
            _hamsterController.EventRankUp += RankUpHandler;
        }

        private void OnEnable()
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
            }

            if (_hamsterController == null)
            {
                _hamsterController = Menu.Get<HamsterController>();
                if (_hamsterController == null)
                {
                    return;
                }
            }

            _interactable = _button.interactable;
            if (_interactable)
            {
                StartAnimate();
            }

            _button.onClick.AddListener(RestartAnimation);
        }

        private void OnDisable()
        {
            transform.DOKill();
            _button.onClick.RemoveListener(RestartAnimation);
        }

        private void LateUpdate()
        {
            if (_button == null || _button.interactable == _interactable)
            {
                return;
            }

            _interactable = _button.interactable;
            if (_interactable)
            {
                StartAnimate();
            }
            else
            {
                StopAnimate();
            }
        }

        private void OnDestroy()
        {
            _hamsterController.EventRankUp -= RankUpHandler;
            //if (_hamsterController != null)
            //{
            //}
        }

        public void Deactivate()
        {
            Debug.Log($"HighlightButton: Deactivate");

            StopAnimate();
            Destroy(this);
        }

        private void StartAnimate()
        {
            transform.DOKill();
            transform.localScale = Vector3.one;
            transform.DoScale(scaleTween.value, scaleTween);
        }

        private void StopAnimate()
        {
            transform.DOKill();
            transform.localScale = Vector3.one;
        }

        private bool CheckConditions()
        {
            return Settings.Get<PlayerData>().rank <= activateRank;
        }

        private async void RestartAnimation()
        {
            await UniTaskEx.Delay(1f);
            if (_button.interactable)
            {
                StartAnimate();
            }
        }

        private void RankUpHandler()
        {
            if (CheckConditions())
            {
                return;
            }

            Deactivate();
        }
    }
}