using Anthill.Inject;
using System.Linq;
using UnityEngine;

namespace TopCore.Audio
{
    public class SceneMusic : MonoBehaviour
    {
        [SerializeField]
        protected string[] musicNames;

        [SerializeField]
        protected float mixDuration;

        [SerializeField]
        protected float volume = 1f;

        [SerializeField]
        protected bool loopMusic;

        [SerializeField]
        protected bool shuffleTracks;

        private string _lastClipName;
#if SOUNDMANAGER_SINGLETON
        private SoundManager soundManager = SoundManager.Instance;
#else
        [Inject] private readonly SoundManager _soundManager;
#endif

        private void Awake()
        {
            AntInject.Inject(this);
        }
        private void OnEnable()
        {
            if (loopMusic)
            {
                _soundManager.OnMusicPlayCompleted += PlayNextTrackAfterComplete;
            }
        }

        private void OnDisable()
        {
            if (loopMusic && _soundManager!= null)
            {
                _soundManager.OnMusicPlayCompleted -= PlayNextTrackAfterComplete;
            }
        }

        private void Start()
        {
            StartPlayMusic();
        }

        private void StartPlayMusic()
        {
            if (!enabled)
            {
                return;
            }
            if (shuffleTracks)
            {
                ShuffleTracks();
            }

            _lastClipName = musicNames.FirstOrDefault(music => _soundManager.IsMusicClipPlaying(music));
            if (_lastClipName != null)
            {
                return;
            }

            PlayNextTrack(true);
        }

        private void PlayNextTrackAfterComplete()
        {
            PlayNextTrack(false);
        }

        private void PlayNextTrack(bool mixMusic)
        {
            string[] nextTracks = musicNames.Length > 1 ? musicNames.Where(m => m != _lastClipName).ToArray() : musicNames;
            if (nextTracks.Length == 0)
            {
                Debug.LogWarning("SceneMusic: Next music track not found");
                return;
            }

            _lastClipName = nextTracks[Random.Range(0, nextTracks.Length)];
            _soundManager.PlayMusicClip(_lastClipName, mixMusic ? mixDuration : 0, false, volume);
        }

        public void ShuffleTracks()
        {
            string[] shuffledArray = new string[musicNames.Length];
            musicNames.CopyTo(shuffledArray, 0);
            int count = shuffledArray.Length;
            int last = count - 1;
            for (int i = 0; i < last; ++i)
            {
                int r = Random.Range(i, count);
                (shuffledArray[i], shuffledArray[r]) = (shuffledArray[r], shuffledArray[i]);
            }

            musicNames = shuffledArray;
        }
    }
}