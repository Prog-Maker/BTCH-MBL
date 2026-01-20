using Anthill.Inject;
using DG.Tweening;
using TMPro;
using TopCore.Audio;
using UnityEngine;

namespace TopCore
{
    public class IntVariableUIEffect : IntVariableUI
    {
        public bool rounded;
        public TMP_Text countText;
        public ParticleSystem effect;
        public float scaleValue = 1.1f;
        public float scaleDuration = 0.2f;
        public Ease scaleEase = Ease.InCirc;

        [Inject] private SoundManager _soundManager;
        private Tween _textTween;

        private void Awake()
        {
            AntInject.Inject(this);
            if (effect != null)
            {
                effect.Stop();
            }
        }

        private void OnDisable()
        {
            StopAnimation();
        }

        public void Animate(bool playCollectSound = true)
        {
            icon.transform.DOKill();
            icon.transform.localScale = Vector3.one;
            icon.transform.DOScale(scaleValue, scaleDuration).SetEase(scaleEase).SetLoops(2, LoopType.Yoyo);
            if (effect != null)
            {
                effect.Play();
            }

            if (!playCollectSound)
            {
                return;
            }

            if (_soundManager == null)
            {
                AntInject.Inject(this);
            }

            if (_soundManager != null)
            {
                _soundManager.PlayAudioClip(GameWallet.GetCurrencySound(currencyName), 0.5f);
            }
        }

        public void StopAnimation()
        {
            icon.DOKill();
            _textTween?.Kill();
        }

        public void AddValue(int value, float tweenDuration = 0f)
        {
            if (tweenDuration == 0f)
            {
                intVariable.value += value;
            }
            else
            {
                long curValue = intVariable.value;
                long toValue = intVariable.value + value;

                void UpdateText()
                {
                    countText.text = curValue.ToString();
                }

                void Save()
                {
                    intVariable.value += value;
                }

                _textTween = DOTween.To(() => curValue, x => curValue = x, toValue, 2).OnUpdate(UpdateText).OnComplete(Save);
            }
        }

        protected override void UpdateUI()
        {
            if (countText == null)
            {
                return;
            }

            countText.text = rounded ? intVariable.value.Round() : intVariable.value.ToString();
        }
    }
}