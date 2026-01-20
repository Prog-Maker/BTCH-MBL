using System;
using System.Collections;
using UnityEngine;

namespace TopCore
{
    public abstract class BasePoolObject : MonoBehaviour, IPoolObject
    {
        public event Action EventReturnToPool;
        public string elementID { get; set; }
        public new Rigidbody rigidbody { get; private set; }
        public TrailRenderer trailRenderer { get; private set; }

        private bool _isInitialized;

        private Coroutine _resetCoroutine;
        private Vector3 _originScale;

        public virtual void Initialize(string aElementID, Action<GameObject> actionAfterInit = null)
        {
            if (!_isInitialized)
            {
                elementID = aElementID;
                rigidbody = GetComponent<Rigidbody>();
                trailRenderer = GetComponent<TrailRenderer>();
                _originScale = transform.localScale;
                _isInitialized = true;
            }

            actionAfterInit?.Invoke(gameObject);
        }

        public virtual void ReturnToPool()
        {
            if (_resetCoroutine != null)
            {
                StopCoroutine(_resetCoroutine);
                _resetCoroutine = null;
            }

            if (!Application.isPlaying)
            {
                return;
            }

            EventReturnToPool?.Invoke();
            this.gameObject.SetActive(false);

            transform.localScale = _originScale;
        }

        public virtual void PrewarmAndReset()
        {
            _resetCoroutine = StartCoroutine(ResetOnNextFrame());
        }

        private IEnumerator ResetOnNextFrame()
        {
            transform.localScale = Vector3.zero;
            yield return new WaitForEndOfFrame();
            transform.localScale = _originScale;
            ReturnToPool();
        }
    }
}