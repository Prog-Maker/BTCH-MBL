using System.Collections;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore.TweenAnimator
{
    public class TweenAnimatorShake : TweenAnimatorBase
    {
        public bool playOnStart;
        [ShowIf(nameof(playOnStart))] public bool isLooped;
        [ShowIf(nameof(isLooped))] public float delay = 1f;
        [ShowIf(nameof(isLooped))] public float playInterval = 1f;

        private void Start()
        {
            if (playOnStart)
            {
                if (isLooped)
                {
                    StartCoroutine(PlayInLoop());
                }
                else
                {
                    _ = Shake();
                }
            }
        }

        private IEnumerator PlayInLoop()
        {
            yield return new WaitForSeconds(delay);
            while (enabled)
            {
                _ = Shake();
                yield return new WaitForSeconds(playInterval);
            }
        }

        public async UniTask Shake(bool instant = false, float delay = 0)
        {
            if (playFeedback)
            {
                feedbackController.PlayAllFeedbacks(feedback);
            }

            if (playParticle && particle != null)
            {
                particle.Play();
            }

            await tweenAnimationJob.ExecuteAsync(instant, delay, tokenSource.Token);
        }

        #region Protected Methods

        protected override void ExecuteDebug()
        {
            _ = Shake();
        }

        #endregion Protected Methods
    }
}