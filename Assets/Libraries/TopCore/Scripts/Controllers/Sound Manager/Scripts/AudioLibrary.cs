// ReSharper disable UnusedMember.Global

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace TopCore.Audio
{
    [CreateAssetMenu(fileName = "AudioLibrary", menuName = "Data/TopCore/AudioLibrary", order = 1)]
    public class AudioLibrary : ScriptableObject
    {
        #region Inner Classes
        public enum AudioClipLifeTime
        {
            DestroyOnSceneChange = 0,
            DestroyAfterPlay = 1,
            DontDestroy = 2
        }

        [Serializable]
        public class AudioClipItem
        {
            public string audioClipName;
            public AudioClipLifeTime lifeTime;
            public AssetReference audioClipReference;

            [NonSerialized]
            public AudioClip audioClip;

            [NonSerialized]
            public AsyncOperationHandle asyncOperationHandle;
        }
        #endregion Inner Classes

        public AudioClipItem[] sounds;
        public AudioClipItem[] music;

        [NonSerialized]
        private readonly List<AudioClipItem> _audioPool = new();

        public bool ContainSoundName(string soundName)
        {
            return sounds.FirstOrDefault(s => s.audioClipName == soundName) != null;
        }

        public bool ContainSoundReference(AssetReference clipReference)
        {
            return clipReference != null && sounds.Any(s => s.audioClipReference != null && s.audioClipReference.AssetGUID == clipReference.AssetGUID);
        }

        public void GetSoundClip(string soundName, Action<AudioClip> callback)
        {
            GetAudioClip(soundName, sounds, callback);
        }

        public void GetSoundClip(AssetReference clipReference, Action<AudioClip> callback)
        {
            GetAudioClip(clipReference, sounds, callback);
        }

        public bool ContainMusic(string musicName)
        {
            return music.FirstOrDefault(s => s.audioClipName == musicName) != null;
        }

        public void GetMusicClip(string musicName, Action<AudioClip> callback)
        {
            GetAudioClip(musicName, music, callback);
        }

        public void DestroyPoolItemsExceptList(AudioClipLifeTime lifeTime, List<string> clipNames = null)
        {
            clipNames ??= new List<string>();
            var itemsForDelete = _audioPool.Where(a => a.lifeTime == lifeTime && !clipNames.Contains(a.audioClipName)).ToArray();
            foreach (var item in itemsForDelete)
            {
                item.audioClip = null;
                _audioPool.Remove(item);
                Addressables.Release(item.asyncOperationHandle);
            }
        }

        public void DestroyPoolItemsInList(AudioClipLifeTime lifeTime, List<string> clipNames = null)
        {
            clipNames ??= new List<string>();
            var itemsForDelete = _audioPool.Where(a => a.lifeTime == lifeTime && clipNames.Contains(a.audioClipName)).ToArray();
            foreach (var item in itemsForDelete)
            {
                item.audioClip = null;
                _audioPool.Remove(item);
                Addressables.Release(item.asyncOperationHandle);
            }
        }

        private void GetAudioClip(string clipName, IEnumerable<AudioClipItem> array, Action<AudioClip> onComplete)
        {
            var audioClipPoolItem = _audioPool.FirstOrDefault(a => a.audioClipName == clipName);
            if (audioClipPoolItem != null)
            {
                onComplete.Invoke(audioClipPoolItem.audioClip);
                return;
            }

            var audioClipItem = array.FirstOrDefault(a => a.audioClipName == clipName);
            if (audioClipItem == null)
            {
                onComplete.Invoke(null);
                return;
            }

            audioClipItem.asyncOperationHandle = Addressables.LoadAssetAsync<AudioClip>(audioClipItem.audioClipReference);

            audioClipItem.asyncOperationHandle.Completed += operation =>
            {
                audioClipItem.audioClip = (AudioClip)operation.Result;
                _audioPool.Add(audioClipItem);
                onComplete.Invoke(audioClipItem.audioClip);
            };
        }

        private void GetAudioClip(AssetReference clipReference, IEnumerable<AudioClipItem> array, Action<AudioClip> onComplete)
        {
            if (clipReference == null)
            {
                onComplete.Invoke(null);
                return;
            }

            var audioClipPoolItem = _audioPool.FirstOrDefault(a => a.audioClipReference != null && a.audioClipReference.AssetGUID == clipReference.AssetGUID);
            if (audioClipPoolItem != null)
            {
                onComplete.Invoke(audioClipPoolItem.audioClip);
                return;
            }

            var audioClipItem = array.FirstOrDefault(a => a.audioClipReference != null && a.audioClipReference.AssetGUID == clipReference.AssetGUID);
            if (audioClipItem == null)
            {
                onComplete.Invoke(null);
                return;
            }

            audioClipItem.asyncOperationHandle = Addressables.LoadAssetAsync<AudioClip>(audioClipItem.audioClipReference);

            audioClipItem.asyncOperationHandle.Completed += operation =>
            {
                audioClipItem.audioClip = (AudioClip)operation.Result;
                _audioPool.Add(audioClipItem);
                onComplete.Invoke(audioClipItem.audioClip);
            };
        }
    }
}