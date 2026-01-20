using Cysharp.Threading.Tasks;

namespace TopCore.TweenAnimator
{
    public class TweenAnimatorShowHide : TweenAnimatorBase
    {
        public TweenAnimationJobData hideTweenAnimationJobData;

        private TweenAnimationJob _hideTweenAnimationJob;

        protected override void Awake()
        {
            base.Awake();
            _hideTweenAnimationJob = hideTweenAnimationJobData.GetJob<TweenAnimationJob>(animationRect);
        }
        
        public async UniTask Show(bool instant = false, float delay = 0)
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

        public async UniTask Hide(bool instant = false, float delay = 0)
        {
            if (playFeedback)
            {
                feedbackController.PlayAllFeedbacks(feedback);
            }

            if (playParticle && particle != null)
            {
                particle.Play();
            }

            await _hideTweenAnimationJob.ExecuteAsync(instant, delay, tokenSource.Token);
        }

        #region Protected Methods

        protected override void ExecuteDebug()
        {
            _ = Show();
        }


        #endregion Protected Methods
    }
}