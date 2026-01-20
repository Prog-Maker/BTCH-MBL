using System;
using System.Collections.Generic;
using Anthill.Inject;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace StandaloneHumster
{
    public class EnemyCoin : MonoBehaviour
    {
        public PoolObject poolObject;
        public int coinsCount = 20;
        public Image coinIcon;

        [Header("Coin Tween")]
        public float explodeRadius;
        public Vector2 explodeRadiusRange;

        public float coinsScaleStart = 0.5f;
        public float coinsScaleEnd = 0.2f;
        public float explodeTweenDuration = 0.5f;
        public Ease explodeTweenEase = Ease.InSine;
        public float moveTweenDelay = 0.5f;
        public float moveTweenDuration = 1f;
        public Ease moveTweenEase = Ease.InSine;
        public float betweenCoinsInterval = 0.06f;

        [Inject] private GameManagerMaster _gameManagerMaster;

        private readonly List<Image> _coins = new List<Image>();
        private Transform _coinTarget;
        private Action _coinTargetReached;
        private int _coinsCollected;
        private int _coinsCount;




        private void Awake()
        {
            this.InjectMono();
            CreateCoinPool();
            coinIcon.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            //_gameManager.EventPause += OnPause;
        }

        private void OnDisable()
        {
            //_gameManager.EventPause -= OnPause;
        }

        private void OnPause(bool value)
        {
            if (!value)
            {
                return;
            }

            foreach (var coin in _coins)
            {
                coin.SetAlpha(0f);
            }
        }

        public void Init(Transform coinsTarget, Action coinReachedCallback, int spawnCoinsCount = 0)
        {
            _coinsCount = spawnCoinsCount;
            if (_coinsCount > coinsCount || _coinsCount == 0)
            {
                _coinsCount = coinsCount;
            }
            _coinTarget = coinsTarget;
            _coinTargetReached = coinReachedCallback;
        }

        public void Claim(float startDelay = 0, bool needShake = true)
        {
            _coinsCollected = 0;
            float moveDelay = 0;
            for (int i = 0; i < _coinsCount; i++)
            {
                var coin = _coins[i];
                coin.gameObject.SetActive(true);
                var target = RandomPointOnCircleEdge(explodeRadiusRange != Vector2.zero ? explodeRadiusRange.GetRandom() : explodeRadius);//Random.insideUnitCircle * explodeRadius;

                void TargetReached()
                {
                    coin.gameObject.SetActive(false);
                    coin.transform.localScale = Vector3.one;
                    coin.rectTransform.localPosition = Vector3.zero;
                    _coinTargetReached.Invoke();
                    _coinsCollected++;
                    //Debug.Log($"TargetReached: _coinsCollected = {_coinsCollected} _coinsCount = {_coinsCount} _coins.Count = {_coins.Count}");
                    if (_coinsCollected == _coinsCount)
                    {
                        poolObject.ReturnToPool();
                    }
                }

                float delay = moveDelay;

                void MoveToTarget()
                {
                    if (needShake)
                    {
                        delay += moveTweenDelay;
                        coin.rectTransform.DOShakePosition(delay, 4, fadeOut: false);
                    }

                    coin.rectTransform.DOMove(_coinTarget.position, moveTweenDuration).SetDelay(delay).SetEase(moveTweenEase)
                        .OnComplete(TargetReached);
                    coin.rectTransform.DOScale(Vector3.one * coinsScaleEnd, moveTweenDuration).SetDelay(delay).SetEase(moveTweenEase);
                }

                coin.rectTransform.DOAnchorPos(target, explodeTweenDuration).SetDelay(startDelay).SetEase(explodeTweenEase).OnComplete(MoveToTarget);
                coin.rectTransform.DOScale(Vector3.one * coinsScaleStart, explodeTweenDuration).SetDelay(startDelay).SetEase(explodeTweenEase);
                moveDelay += betweenCoinsInterval;
            }
        }

        private Vector3 RandomPointOnCircleEdge(float radius)
        {
            var vector2 = Random.insideUnitCircle.normalized * radius;
            return new Vector3(vector2.x, vector2.y, 0);
        }
        private void CreateCoinPool()
        {
            for (int i = 0; i < coinsCount; i++)
            {
                var coin = Instantiate(coinIcon, coinIcon.transform.parent);
                coin.gameObject.SetActive(false);
                _coins.Add(coin);
            }
        }
    }
}