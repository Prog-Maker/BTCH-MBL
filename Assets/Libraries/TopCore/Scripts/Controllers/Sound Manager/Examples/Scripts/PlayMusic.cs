using TopCore.Audio;
using UnityEngine;

namespace TopCore.Examples
{
    public class PlayMusic : MonoBehaviour
    {
        public float fadeDuration = 2f;
        public float mixDuration = 5f;
        public string[] musics;
        private int lastClipId;
        private int curIndex;

#if SOUNDMANAGER_SINGLETON
        private SoundManager soundManager = SoundManager.Instance;
#else
        private SoundManager soundManager = null;
#endif

        public void PlayNextMusic()
        {
            string musicClipName = GetNextClip();
            lastClipId = soundManager.PlayMusicClip(musicClipName, fadeDuration, false);
        }

        public void PlayNextMusicWithMix()
        {
            string musicClipName = GetNextClip();
            lastClipId = soundManager.PlayMusicClipWithMix(musicClipName, mixDuration, false);
        }

        public void StopPlayLastMusic()
        {
            soundManager.StopPlayMusic(fadeDuration);
        }

        public void PauseResumeLastMusic()
        {
            if (soundManager.IsMusicClipPlaying(lastClipId))
            {
                soundManager.PausePlayingClip(lastClipId);
            }
            else
            {
                soundManager.ResumeClipIfInPause(lastClipId);
            }
        }

        public void PlayNextMusicAfterCurrent()
        {
            string musicClip = GetNextClip();
            soundManager.PlayMusicClipAfterCurrentWithMix(musicClip, mixDuration);
        }

        private string GetNextClip()
        {
            curIndex++;
            if (curIndex == musics.Length)
            {
                curIndex = 0;
            }

            return musics[curIndex];
        }
    }
}