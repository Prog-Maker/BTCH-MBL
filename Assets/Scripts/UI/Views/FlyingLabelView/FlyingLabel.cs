using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace TopCore.UI
{
    public class FlyingLabel : MonoBehaviour
    {
        public TMP_Text labelText;

        [Header("Move")]
        public Vector3 moveDirection;

        public float lifeTime;
        public float moveSpeed;
        public float moveDelay;
        public Ease moveEase = Ease.InSine;

        [Header("ShowHide")]
        public CanvasGroup canvasGroup;

        public float showDuration = 0.1f;
        public float hideDuration = 0.5f;
        public Ease showEase = Ease.InSine;
        public Ease hideEase = Ease.InSine;

        private Transform _parent;

        private void Awake()
        {
            _parent = canvasGroup.transform.parent;
        }

        private void OnDisable()
        {
            canvasGroup.DOKill();
        }

        public void Show(Vector3 position, string text, Transform container = null)
        {
            canvasGroup.gameObject.SetActive(true);
            labelText.text = text;
            if (container != null)
            {
                canvasGroup.transform.SetParent(container);
                canvasGroup.transform.localPosition = position;
            }
            else
            {
                canvasGroup.transform.position = position;
            }

            canvasGroup.alpha = 0;

            float distance = lifeTime / moveSpeed;
            var sequence = DOTween.Sequence();
            sequence.Join(canvasGroup.DOFade(1f, showDuration).SetEase(showEase));
            sequence.Join(canvasGroup.transform.DOBlendableMoveBy(moveDirection * distance, lifeTime).SetEase(moveEase).SetDelay(moveDelay));
            sequence.Insert(0.7f, canvasGroup.DOFade(0f, hideDuration).SetEase(hideEase).SetDelay(moveDelay));
            sequence.OnComplete(Hide);
        }

        public void Hide()
        {
            canvasGroup.DOKill();
            canvasGroup.transform.SetParent(_parent);
            canvasGroup.gameObject.SetActive(false);
        }
    }
}