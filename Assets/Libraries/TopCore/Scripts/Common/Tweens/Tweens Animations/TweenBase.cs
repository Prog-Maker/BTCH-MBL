using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    /// TweenMove v.1.0.0 | 19.01.2024
    /// Базовый скрипт для управления объектов через DOTween
    /// </summary>
    public abstract class TweenBase : MonoBehaviour
    {
        [Header("Base")]
        public bool loop = true;
        [ShowIf("loop")] public LoopType loopType = LoopType.Yoyo;
        [ShowIf("loop")] public int loopsCount = -1;
        public Ease ease = Ease.InSine;
        public float duration = 1f;
        public bool useStartDelayRange;
        [HideIf("useStartDelayRange")] public float startDelay;
        [ShowIf("useStartDelayRange")] public Vector2 startDelayRange;
        public bool ignoreTimeScale;
        public bool relative;

        private Vector3 _position;
        private Vector3 _scale;

        private void Awake()
        {
            SetInitialReferences();
        }

        private void OnEnable()
        {
            StartTween();
        }

        private void OnDisable()
        {
            transform.DOKill();
            ResetObject();
        }

        protected virtual void SetInitialReferences()
        {
            _position = transform.localPosition;
            _scale = transform.localScale;
        }

        protected virtual void StartTween()
        {

        }

        protected virtual void ResetObject()
        {
            transform.localPosition = _position;
            transform.localScale = _scale;
        }
    }
}