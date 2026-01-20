using Anthill.Cameras;
using Anthill.Inject;
using System.Threading.Tasks;
using TopCore.Audio;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    /// FeedbackController v.1.1.0 | 18.01.2024
    /// Контроллер для удобного воспроизведения звуков, эффектов, вибраций, шейка камеры 
    /// </summary>
    public class FeedbackController : MonoBehaviour
    {
        [Inject] private AsyncPooler _asyncPooler;
        [Inject] private SoundManager _soundManager;
        private bool _isInitialized;

        #region Unity Calls

        private void Start()
        {
            Initialize();
        }

        #endregion Unity Calls

        #region Public Methods

        public async Task<FeedbackToken> PlayFeedbacksAsync(Feedback feedback, FeedbackTypes feedbackTypes = FeedbackTypes.All, Vector3 spawnPosition = default)
        {
            var feedbackToken = new FeedbackToken();
            //Initialize();
            if (feedback.useParticle && feedbackTypes.HasFlag(FeedbackTypes.Particle))
            {
                var effect = await _asyncPooler.SpawnAsync(feedback.effectName, spawnPosition + feedback.offset);
                feedbackToken.particle = effect.gameObject.GetComponent<ParticleSystem>();
            }

            if (feedback.useSound && feedbackTypes.HasFlag(FeedbackTypes.Sound))
            {
                feedbackToken.audioId = _soundManager.PlayAudioClip(feedback.soundName, feedback.volumeProportion);
            }

            if (feedback.useHaptic && feedbackTypes.HasFlag(FeedbackTypes.Haptic))
            {
                SimpleHaptic.Vibrate(feedback.vibrateType);
            }

            if (feedback.shakeCamera && feedbackTypes.HasFlag(FeedbackTypes.Shake))
            {
                AntCameraShake.Current.Shake(feedback.shakePresetName);
            }

            return feedbackToken;
        }

        public async Task<FeedbackToken> PlayAllFeedbacksAsync(Feedback feedback, Vector3 spawnPosition = default)
        {
            return await PlayFeedbacksAsync(feedback, FeedbackTypes.All, spawnPosition);
        }

        public void PlayFeedbacks(Feedback feedback, FeedbackTypes feedbackTypes = FeedbackTypes.All, Vector3 spawnPosition = default)
        {
            if (feedback.useParticle && feedbackTypes.HasFlag(FeedbackTypes.Particle))
            {
                _asyncPooler.Spawn(feedback.effectName, spawnPosition + feedback.offset);
            }

            if (feedback.useSound && feedbackTypes.HasFlag(FeedbackTypes.Sound))
            {
                _soundManager.PlayAudioClip(feedback.soundName, feedback.volumeProportion);
            }

            if (feedback.useHaptic && feedbackTypes.HasFlag(FeedbackTypes.Haptic))
            {
                SimpleHaptic.Vibrate(feedback.vibrateType);
            }

            if (feedback.shakeCamera && feedbackTypes.HasFlag(FeedbackTypes.Shake))
            {
                AntCameraShake.Current.Shake(feedback.shakePresetName);
            }
        }

        public void PlayFeedbacks(Feedback feedback, FeedbackTypes feedbackTypes, Transform container)
        {
            if (feedback.useParticle && feedbackTypes.HasFlag(FeedbackTypes.Particle))
            {
                _asyncPooler.Spawn(feedback.effectName, container, feedback.offset);
            }

            if (feedback.useSound && feedbackTypes.HasFlag(FeedbackTypes.Sound))
            {
                _soundManager.PlayAudioClip(feedback.soundName, feedback.volumeProportion);
            }

            if (feedback.useHaptic && feedbackTypes.HasFlag(FeedbackTypes.Haptic))
            {
                SimpleHaptic.Vibrate(feedback.vibrateType);
            }

            if (feedback.shakeCamera && feedbackTypes.HasFlag(FeedbackTypes.Shake))
            {
                AntCameraShake.Current.Shake(feedback.shakePresetName);
            }
        }

        public void PlaySoundFeedbacks(Feedback feedback, float volumeProportion)
        {
            if (feedback.useSound)
            {
                _soundManager.PlayAudioClip(feedback.soundName, volumeProportion);
            }
        }

        public void PlayAllFeedbacks(Feedback feedback, Vector3 spawnPosition = default)
        {
            PlayFeedbacks(feedback, FeedbackTypes.All, spawnPosition);
        }

        #endregion Public Methods

        #region Private Methods

        private void Initialize()
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;
            this.InjectMono();
        }

        #endregion Private Methods
    }
}