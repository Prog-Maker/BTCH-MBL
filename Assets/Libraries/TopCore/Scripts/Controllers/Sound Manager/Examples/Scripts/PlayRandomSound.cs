using System.Collections;
using System.Collections.Generic;
using TopCore.Audio;
using UnityEngine;

namespace TopCore.Examples
{
    public class PlayRandomSound : MonoBehaviour
    {
        public string[] clipNames;
        public bool fadeMusic;

#if SOUNDMANAGER_SINGLETON
        private SoundManager soundManager = SoundManager.Instance;
#else
        private SoundManager soundManager = null;
#endif

        public void PlayRandomClip()
        {
            if (clipNames.Length == 0)
            {
                return;
            }
            string clip = clipNames[Random.Range(0, clipNames.Length)];
            soundManager.PlayAudioClip(clip, 1, fadeMusic);
        }

    }
}
