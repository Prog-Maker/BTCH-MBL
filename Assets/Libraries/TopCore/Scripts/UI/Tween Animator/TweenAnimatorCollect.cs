using Cysharp.Threading.Tasks;
using UnityEngine;

namespace TopCore.TweenAnimator
{
    public class TweenAnimatorCollect : TweenAnimatorBase
    {
        public async UniTask Collect(Transform target, bool instant = false, float delay = 0)
        {
            if (playFeedback)
            {
                feedbackController.PlayAllFeedbacks(feedback, transform.position);
            }

            if (playParticle && particle != null)
            {
                particle.Play();
            }
            tweenAnimationJob.Initialize(target);
            await tweenAnimationJob.ExecuteAsync(instant, delay); //, tokenSource.Token
        }

        //#region Protected Methods

        //protected override void ExecuteDebug()
        //{
        //    _ = Collect();
        //}

        //#endregion Protected Methods
    }
}