// ReSharper disable UnusedMember.Global
#define SOUNDMANAGER_ADDRESSABLE

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if SOUNDMANAGER_ADDRESSABLE

using UnityEngine.AddressableAssets;

#endif

using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace TopCore.Audio
{
    /// <summary>
    ///     AttributeSaver v.1.6.0 | 18.01.2024
    ///     Воспроизведение звуков и музыки в игре
    /// </summary>
    public class SoundManager :
#if SOUNDMANAGER_SINGLETON
        Singleton<SoundManager>
#else
    MonoBehaviour
#endif
    {
        private const string MUSIC_VOLUME_EXPOSED_NAME = "MusicVolume";
        private const string SOUND_VOLUME_EXPOSED_NAME = "SoundVolume";
        private const float WAIT_FINISHED_CHECK_INTERVAL = 1f;
        private const float MIN_VOLUME = 0.0001f;

        [Header("Mixer")]
        public AudioMixer audioMixer;

        public AudioMixerGroup soundMixerGroup;
        public AudioMixerGroup musicMixerGroup;

        [Header("Voice Over")]
        public float fadeMusicDuration = 0.3f;

        public float fadedVolumeRatio = 0.5f;

        public List<AudioLibrary> audioLibraries = new();
        public bool dontDestroyOnLoad;

        private readonly SavableValue<bool> _soundEnabled = new("SoundManager.soundEnabled", true);
        private readonly SavableValue<bool> _musicEnabled = new("SoundManager.musicEnabled", true);
        private readonly SavableValue<float> _soundVolume = new("SoundManager.soundVolume", 1f);
        private readonly SavableValue<float> _musicVolume = new("SoundManager.musicVolume", 0.85f);

        private readonly Dictionary<int, AudioSourceData> _sourceMedia = new();
        private Coroutine _nextMusicCoroutine;
        private Coroutine _fadeMusicCoroutine;

        private int _audioCodeIndex;

        #region Props

        public event Action OnMusicPlayCompleted;

        public bool soundEnabled
        {
            get => _soundEnabled.value;
            set
            {
                if (_soundEnabled.value == value)
                {
                    return;
                }

                //foreach (var sourceData in sourceMedia.Values.Where(sourceData => !sourceData.IsMusic))
                //{
                //    sourceData.Source.volume = value ? sourceData.RequestedVolume * soundVolume.Value : 0;
                //}

                float volume = value ? _soundVolume.value : MIN_VOLUME;
                audioMixer.SetFloat(SOUND_VOLUME_EXPOSED_NAME, Mathf.Log10(volume) * 20);

                _soundEnabled.value = value;
            }
        }

        public bool musicEnabled
        {
            get => _musicEnabled.value;
            set
            {
                if (_musicEnabled.value == value)
                {
                    return;
                }

                foreach (var sourceData in _sourceMedia.Values.Where(sourceData => sourceData.isMusic))
                {
                    sourceData.source.volume = value ? sourceData.requestedVolume * _musicVolume.value : 0;
                }

                float volume = value ? _musicVolume.value : MIN_VOLUME;
                audioMixer.SetFloat(MUSIC_VOLUME_EXPOSED_NAME, Mathf.Log10(volume) * 20);

                _musicEnabled.value = value;
            }
        }

        public float soundVolume
        {
            get => _soundVolume.value;
            set
            {
                value = value switch
                {
                    > 1 => 1,
                    < 0 => 0,
                    _ => value
                };

                _soundVolume.value = value;
                if (_soundVolume.value < MIN_VOLUME)
                {
                    _soundVolume.value = MIN_VOLUME;
                }

                if (!_soundEnabled.value)
                {
                    return;
                }
                audioMixer.SetFloat(SOUND_VOLUME_EXPOSED_NAME, Mathf.Log10(_soundVolume.value) * 20);
                //foreach (var sourceData in sourceMedia.Values.Where(sourceData => !sourceData.IsMusic))
                //{
                //    sourceData.Source.volume = sourceData.RequestedVolume * soundVolume.Value;
                //}
            }
        }

        public float musicVolume
        {
            get => _musicVolume.value;
            set
            {
                value = value switch
                {
                    > 1 => 1,
                    < 0 => 0,
                    _ => value
                };

                _musicVolume.value = value;
                if (_musicVolume.value < MIN_VOLUME)
                {
                    _musicVolume.value = MIN_VOLUME;
                }

                if (!_musicEnabled.value)
                {
                    return;
                }
                audioMixer.SetFloat(MUSIC_VOLUME_EXPOSED_NAME, Mathf.Log10(_musicVolume.value) * 20);
                //foreach (var sourceData in sourceMedia.Values.Where(sourceData => sourceData.IsMusic))
                //{
                //    sourceData.Source.volume = sourceData.RequestedVolume * musicVolume.Value;
                //}
            }
        }

        #endregion Props

        private GameObject _sounds;
        private GameObject _musics;

        private void Awake()
        {
#if SOUNDMANAGER_SINGLETON
            if (gameObject != Instance.gameObject)
            {
                Destroy(gameObject);
                return;
            }
#endif
            if (dontDestroyOnLoad)
            {
                DontDestroyOnLoad(this);
            }

            Initialization();
            OnSettingsChanged();
        }

        private void Start()
        {
            AddSettingsListener();
        }

        private void AddSettingsListener()
        {
            //AntEngine.Get<Menu>().Get<SettingsController>().EventSettingsChanged += OnSettingsChanged;
        }

        private void OnSettingsChanged()
        {
            //var saveBox = SaveBoxLoader.Load();
            //soundEnabled = saveBox.enableSounds;
            //musicEnabled = saveBox.enableMusic;
        }

        private void Initialization()
        {
            _sounds = new GameObject("Sounds");
            _sounds.transform.SetParent(transform);
            _musics = new GameObject("Musics");
            _musics.transform.SetParent(transform);

            SceneManager.activeSceneChanged += OnActiveSceneChanged;

            StartCoroutine(UpdateMixerValues());
        }

        private IEnumerator UpdateMixerValues()
        {
            yield return new WaitForEndOfFrame();

            //Update mixer with loaded values
            float volume = _soundEnabled.value ? _soundVolume.value : MIN_VOLUME;
            audioMixer.SetFloat(SOUND_VOLUME_EXPOSED_NAME, Mathf.Log10(volume) * 20);

            volume = _musicEnabled.value ? _musicVolume.value : MIN_VOLUME;
            audioMixer.SetFloat(MUSIC_VOLUME_EXPOSED_NAME, Mathf.Log10(volume) * 20);
        }

        #region Public Methods

        public AudioSource AudioSourceByID(int audioId)
        {
            var data = GetSourceData(audioId);
            if (data != null)
            {
                return data.source;
            }

            Debug.LogWarning($"Cant' from audio data with id {audioId}");
            return null;
        }

        #endregion Public Methods

        #region Music

        public int PlayMusicClipWithMix(string clipName, float mixDuration = 0, bool loop = true, float volumeProportion = 1)
        {
            var audioLibrary = GetAudioLibraryByMusicClip(clipName);
            if (audioLibrary == null)
            {
                return -1;
            }

            void PlayMusic(AudioClip clip)
            {
                PlayMusicClipWithMix(clip, mixDuration, loop, volumeProportion);
                _sourceMedia[_audioCodeIndex].audioClipName = clipName;
            }

            audioLibrary.GetMusicClip(clipName, PlayMusic);
            return _audioCodeIndex + 1;
        }

        public int PlayMusicClipWithMix(AudioClip clip, float mixDuration = 0, bool loop = true, float volumeProportion = 1)
        {
            if (mixDuration < 0)
            {
                mixDuration = 0;
            }

            if (volumeProportion > 1)
            {
                volumeProportion = 1;
            }
            else if (volumeProportion < 0)
            {
                volumeProportion = 0;
            }

            StopAllCoroutines();
            StopPlayMusic(mixDuration);
            ScanForEndedSources();

            var source = _musics.AddComponent<AudioSource>();
            source.clip = clip;
            source.outputAudioMixerGroup = musicMixerGroup;
            source.loop = loop;
            source.priority = 0;
            source.spatialBlend = 0;
            source.minDistance = 0.06f;

            _audioCodeIndex++;
            var data = new AudioSourceData
            {
                audioId = _audioCodeIndex,
                isMusic = true,
                onPause = false,
                requestedVolume = volumeProportion,
                source = source
            };

            float volume = _musicEnabled.value ? volumeProportion * _musicVolume.value : 0;
            _sourceMedia.Add(_audioCodeIndex, data);
            source.volume = mixDuration == 0 ? volume : 0;
            source.Play();

            if (mixDuration > 0)
            {
                StartCoroutine(DoFade(source, mixDuration, volume));
            }

            return _audioCodeIndex;
        }

        public int PlayMusicClip(string clipName, float fadeDuration = 0, bool loop = true, float volumeProportion = 1)
        {
            var audioLibrary = GetAudioLibraryByMusicClip(clipName);
            if (audioLibrary == null)
            {
                return -1;
            }

            void PlayMusic(AudioClip clip)
            {
                PlayMusicClip(clip, fadeDuration, loop, volumeProportion);
                _sourceMedia[_audioCodeIndex].audioClipName = clipName;
            }

            audioLibrary.GetMusicClip(clipName, PlayMusic);
            return _audioCodeIndex + 1;
        }

        public int PlayMusicClip(AudioClip clip, float fadeDuration = 0, bool loop = true, float volumeProportion = 1)
        {
            if (fadeDuration < 0)
            {
                fadeDuration = 0;
            }

            if (volumeProportion > 1)
            {
                volumeProportion = 1;
            }
            else if (volumeProportion < 0)
            {
                volumeProportion = 0;
            }

            StopAllCoroutines();
            bool musicPlaying = StopPlayMusic(fadeDuration);
            ScanForEndedSources();

            var source = _musics.AddComponent<AudioSource>();
            source.outputAudioMixerGroup = musicMixerGroup;
            source.clip = clip;
            source.loop = loop;
            source.priority = 0;
            source.spatialBlend = 0;
            source.minDistance = 0.06f;

            _audioCodeIndex++;
            var data = new AudioSourceData
            {
                audioId = _audioCodeIndex,
                isMusic = true,
                onPause = false,
                requestedVolume = volumeProportion,
                source = source
            };

            float volume = _musicEnabled.value ? volumeProportion * _musicVolume.value : 0;
            _sourceMedia.Add(_audioCodeIndex, data);

            if (fadeDuration == 0)
            {
                source.volume = volume;
                source.Play();
                StartCoroutine(WaitForPlayFinished(source));
            }
            else
            {
                source.volume = 0;
                float delay = musicPlaying ? fadeDuration : 0;
                StartCoroutine(DoFadeAfterDelay(source, fadeDuration, volume, delay));
            }

            return _audioCodeIndex;
        }

        public int PlayMusicClipAfterCurrentWithMix(string clipName, float fadeDuration = 0, bool loop = true, float volumeProportion = 1)
        {
            var audioLibrary = GetAudioLibraryByMusicClip(clipName);
            if (audioLibrary == null)
            {
                return -1;
            }

            void PlayMusic(AudioClip clip)
            {
                PlayMusicClipAfterCurrentWithMix(clip, fadeDuration, loop, volumeProportion);
                _sourceMedia[_audioCodeIndex].audioClipName = clipName;
            }

            audioLibrary.GetMusicClip(clipName, PlayMusic);
            return _audioCodeIndex + 1;
        }

        public void PlayMusicClipAfterCurrentWithMix(AudioClip clip, float mixDuration = 0, bool loop = false, float volumeProportion = 1)
        {
            var currentMusic = GetPrevMusic();

            void PlayNextMusic()
            {
                PlayMusicClipWithMix(clip, mixDuration, loop, volumeProportion);
            }

            if (currentMusic == null)
            {
                PlayNextMusic();
                return;
            }

            if (_nextMusicCoroutine != null)
            {
                StopCoroutine(_nextMusicCoroutine);
            }

            _nextMusicCoroutine = StartCoroutine(WaitForPlayFinished(currentMusic.source, mixDuration, PlayNextMusic));
        }

        public int PlayMusicClipAfterCurrent(string clipName, float fadeDuration = 0, bool loop = true, float volumeProportion = 1)
        {
            var audioLibrary = GetAudioLibraryByMusicClip(clipName);
            if (audioLibrary == null)
            {
                return -1;
            }

            void PlayMusic(AudioClip clip)
            {
                PlayMusicClipAfterCurrent(clip, fadeDuration, loop, volumeProportion);
                _sourceMedia[_audioCodeIndex].audioClipName = clipName;
            }

            audioLibrary.GetMusicClip(clipName, PlayMusic);
            return _audioCodeIndex + 1;
        }

        public void PlayMusicClipAfterCurrent(AudioClip clip, float fadeDuration = 0, bool loop = false, float volumeProportion = 1)
        {
            var currentMusic = GetPrevMusic();

            void PlayNextMusic()
            {
                PlayMusicClip(clip, fadeDuration, loop, volumeProportion);
            }

            if (currentMusic == null)
            {
                PlayNextMusic();
                return;
            }

            if (_nextMusicCoroutine != null)
            {
                StopCoroutine(_nextMusicCoroutine);
            }

            _nextMusicCoroutine = StartCoroutine(WaitForPlayFinished(currentMusic.source, fadeDuration, PlayNextMusic));
        }

        private IEnumerator WaitForPlayFinished(AudioSource source, float tillEnd = 0, Action callback = null)
        {
            while (source != null && source.clip.length - source.time > tillEnd) //source.isPlaying
            {
                yield return new WaitForSeconds(WAIT_FINISHED_CHECK_INTERVAL);
            }

            //  Debug.Log("WaitForPlayFinished");
            OnMusicPlayCompleted?.Invoke();
            callback?.Invoke();
        }

        public bool StopPlayMusic(float fadeDuration)
        {
            var prevMusic = GetPrevMusic();

            if (prevMusic == null)
            {
                return false;
            }

            void StopMusic()
            {
                _sourceMedia.Remove(prevMusic.audioId);
                SmartDestroy(prevMusic.source);
            }

            if (fadeDuration == 0)
            {
                StopMusic();
            }
            else
            {
                StartCoroutine(DoFade(prevMusic.source, fadeDuration, 0, StopMusic));
            }

            return true;
        }

        public bool IsMusicClipPlaying(int audioClipId)
        {
            if (!_sourceMedia.ContainsKey(audioClipId))
            {
                return false;
            }

            return _sourceMedia[audioClipId].source != null && _sourceMedia[audioClipId].source.isPlaying;
        }

        public bool IsMusicClipPlaying(AudioClip audioClip)
        {
            var media = _sourceMedia.Values.FirstOrDefault(m => m.source != null && m.source.clip == audioClip && m.source.isPlaying);
            return media != null;
        }

        public bool IsMusicClipPlaying(string audioClipName)
        {
            var media = _sourceMedia.Values.FirstOrDefault(m => m.source != null && m.audioClipName == audioClipName && m.source.isPlaying);
            return media != null;
        }

        public void PauseMusic(bool value)
        {
            var prevMusic = GetPrevMusic();

            if (prevMusic == null)
            {
                return;
            }

            if (value)
            {
                prevMusic.source.Pause();
            }
            else
            {
                prevMusic.source.UnPause();
            }
            prevMusic.onPause = value;
        }

        #endregion Music

        #region Sound

#if SOUNDMANAGER_ADDRESSABLE

        public int PlayAudioClip(AssetReference clipReference, float volumeProportion = 1, bool fadeMusic = false)
        {
            return PlayAudioClip(clipReference, false, volumeProportion, fadeMusic, default, 10f);
        }

        public int PlayAudioClip(AssetReference clipReference, Vector3 position, float maxDistance = 10f)
        {
            return PlayAudioClip(clipReference, false, 1f, false, position, maxDistance);
        }

        public int PlayAudioClipLoop(AssetReference clipReference, float volumeProportion = 1, bool fadeMusic = false)
        {
            return PlayAudioClip(clipReference, true, volumeProportion, fadeMusic, default, 10f);
        }

        public int PlayAudioClipLoop(AssetReference clipReference, Vector3 position, float maxDistance = 10f)
        {
            return PlayAudioClip(clipReference, true, 1f, false, position, maxDistance);
        }

        private int PlayAudioClip(AssetReference clipReference, bool looped, float volumeProportion, bool fadeMusic, Vector3 position, float maxDistance)
        {
            var audioLibrary = GetAudioLibraryByReference(clipReference);
            if (audioLibrary == null)
            {
                return -1;
            }

            _audioCodeIndex++;

            var data = new AudioSourceData
            {
                audioId = _audioCodeIndex,
                isMusic = false,
                onPause = false,
                requestedVolume = volumeProportion,
                source = null
            };

            _sourceMedia.Add(_audioCodeIndex, data);

            int cachedAudioCodeIndex = _audioCodeIndex;
            void PlaySound(AudioClip clip)
            {
                if (!_sourceMedia.Keys.Contains(cachedAudioCodeIndex))
                {
                    //                    Debug.Log($"PlayAudioClip PlaySound NOT FOUND cachedAudioCodeIndex = {cachedAudioCodeIndex} clipName = {clipName}");
                    return;
                }
                //Debug.Log($"PlayAudioClip PlaySound cachedAudioCodeIndex = {cachedAudioCodeIndex}  clipName = {clipName}");
                PlayAudioClip(clip, looped, volumeProportion, fadeMusic, cachedAudioCodeIndex, position, maxDistance);
                _sourceMedia[cachedAudioCodeIndex].audioClipName = clip.name;
            }

            //Debug.Log($"PlayAudioClip audioCodeIndex = {audioCodeIndex} clipName = {clipName}");
            audioLibrary.GetSoundClip(clipReference, PlaySound);
            return _audioCodeIndex;
        }

#endif

        public int PlayAudioClip(string clipName, float volumeProportion = 1, bool fadeMusic = false)
        {
            return PlayAudioClip(clipName, false, volumeProportion, fadeMusic);
        }

        public int PlayAudioClipLoop(string clipName, float volumeProportion = 1, bool fadeMusic = false)
        {
            return PlayAudioClip(clipName, true, volumeProportion, fadeMusic);
        }

        private int PlayAudioClip(string clipName, bool looped = false, float volumeProportion = 1, bool fadeMusic = false)
        {
            var audioLibrary = GetAudioLibraryBySoundClip(clipName);
            if (audioLibrary == null)
            {
                return -1;
            }

            _audioCodeIndex++;

            var data = new AudioSourceData
            {
                audioId = _audioCodeIndex,
                isMusic = false,
                onPause = false,
                requestedVolume = volumeProportion,
                source = null
            };

            _sourceMedia.Add(_audioCodeIndex, data);

            int cachedAudioCodeIndex = _audioCodeIndex;
            void PlaySound(AudioClip clip)
            {
                if (!_sourceMedia.Keys.Contains(cachedAudioCodeIndex))
                {
                    //                    Debug.Log($"PlayAudioClip PlaySound NOT FOUND cachedAudioCodeIndex = {cachedAudioCodeIndex} clipName = {clipName}");
                    return;
                }
                //Debug.Log($"PlayAudioClip PlaySound cachedAudioCodeIndex = {cachedAudioCodeIndex}  clipName = {clipName}");
                PlayAudioClip(clip, looped, volumeProportion, fadeMusic, cachedAudioCodeIndex);
                _sourceMedia[cachedAudioCodeIndex].audioClipName = clipName;
            }

            //Debug.Log($"PlayAudioClip audioCodeIndex = {audioCodeIndex} clipName = {clipName}");
            audioLibrary.GetSoundClip(clipName, PlaySound);
            return _audioCodeIndex;
        }

        public int PlayAudioClip(AudioClip clip, bool looped = false, float volumeProportion = 1, bool fadeMusic = false, int aAudioCodeIndex = -1, Vector3 position = default, float maxDistance = 10f)
        {
            if (volumeProportion > 1)
            {
                volumeProportion = 1;
            }
            else if (volumeProportion < 0)
            {
                volumeProportion = 0;
            }

            ScanForEndedSources();

            if (fadeMusic && clip != null && clip.length > fadeMusicDuration)
            {
                if (_fadeMusicCoroutine != null)
                {
                    StopCoroutine(_fadeMusicCoroutine);
                }

                _fadeMusicCoroutine = StartCoroutine(FadeMusicOnSeconds(clip.length));
            }

            var parentGO = _sounds;
            if (position != default)
            {
                parentGO = new GameObject
                {
                    transform =
                    {
                        position = position
                    }
                };
                parentGO.transform.SetParent(_sounds.transform);
            }
            var source = parentGO.AddComponent<AudioSource>();
            source.clip = clip;
            source.outputAudioMixerGroup = soundMixerGroup;
            source.loop = looped;
            source.spatialBlend = 0;
            source.minDistance = 0.06f;
            if (position != default)
            {
                source.minDistance = 3f;
                source.maxDistance = maxDistance;
                source.spatialBlend = 1f;
                source.rolloffMode = AudioRolloffMode.Linear;
            }

            if (aAudioCodeIndex == -1)
            {
                _audioCodeIndex++;
                var data = new AudioSourceData
                {
                    audioId = _audioCodeIndex,
                    isMusic = false,
                    onPause = false,
                    requestedVolume = volumeProportion,
                    source = source
                };
                _sourceMedia.Add(_audioCodeIndex, data);
            }
            else
            {
                var media = _sourceMedia.FirstOrDefault(s => s.Key == aAudioCodeIndex);
                if (media.Value == null)
                {
                    SmartDestroy(source);
                    return -1;
                }

                media.Value.source = source;
            }

            //Debug.Log($"PlayAudioClip audioCodeIndex = {audioCodeIndex}");
            source.volume = _soundEnabled.value ? volumeProportion * _soundVolume.value : 0;
            source.Play();
            return _audioCodeIndex;
        }

        public void PausePlayingClip(int audioClipId)
        {
            var s = GetSourceData(audioClipId);
            if (s == null)
            {
                return;
            }

            s.source.Pause();
            s.onPause = true;
        }

        public void ResumeClipIfInPause(int audioClipId)
        {
            var s = GetSourceData(audioClipId);
            if (s == null)
            {
                return;
            }

            s.source.UnPause();
            s.onPause = false;
        }

        public void StopPlayingClip(int audioId, float fadeDuration = 0)
        {
            var s = GetSourceData(audioId);
            if (s == null)
            {
                Debug.LogWarning($"StopPlayingClip audioId {audioId} not found");
                return;
            }

            _sourceMedia.Remove(audioId);
            if (s.source == null)
            {
                return;
            }
            void StopPlay()
            {
                //Debug.Log($"StopPlayingClip StopPlay audioId = {audioId} name = {s.AudioClipName} s.Source = {s.Source.clip.name}");
                s.source.Stop();
                SmartDestroy(s.source);
            }

            if (fadeDuration == 0)
            {
                StopPlay();
            }
            else
            {
                StartCoroutine(DoFade(s.source, fadeDuration, 0, StopPlay));
            }
        }

        public void StopPlayingClip(string clipName, float fadeDuration = 0)
        {
            var sources = _sourceMedia.Values.Where(m => m != null && m.source != null && m.source.clip != null && m.source.clip.name == clipName).ToArray();
            if (!sources.Any())
            {
                return;
            }

            void StopMusic(AudioSourceData data)
            {
                data.source.Stop();
                SmartDestroy(data.source);
            }

            foreach (var source in sources)
            {
                _sourceMedia.Remove(source.audioId);
                if (fadeDuration == 0)
                {
                    StopMusic(source);
                }
                else
                {
                    StartCoroutine(DoFade(source.source, fadeDuration, 0, () => StopMusic(source)));
                }
            }
        }

        public void StopPlayingClip(AudioClip clip, float fadeDuration = 0)
        {
            var sources = _sourceMedia.Values.Where(m => m.source.clip == clip).ToArray();
            if (!sources.Any())
            {
                return;
            }

            void StopMusic(AudioSourceData data)
            {
                data.source.Stop();
                SmartDestroy(data.source);
            }

            foreach (var source in sources)
            {
                _sourceMedia.Remove(source.audioId);
                if (fadeDuration == 0)
                {
                    StopMusic(source);
                }
                else
                {
                    StartCoroutine(DoFade(source.source, fadeDuration, 0, () => StopMusic(source)));
                }
            }
        }

        public void StopPlayAllSounds(float fadeDuration = 0)
        {
            var soundsSourceMedia = _sourceMedia.Values.Where(m => !m.isMusic).ToArray();
            foreach (var media in soundsSourceMedia)
            {
                StopPlayingClip(media.audioId, fadeDuration);
            }
        }

        public bool IsAudioClipPlaying(int audioId)
        {
            var s = GetSourceData(audioId);
            return s != null && s.source.isPlaying;
        }

        public bool IsAudioClipPlaying(AudioClip clip)
        {
            var sources = _sourceMedia.Values.Where(m => m.source.clip == clip).ToArray();
            return sources.Length != 0 && sources.Any(s => s.source.isPlaying);
        }

        #endregion Sound

        #region Utils

        private AudioSourceData GetPrevMusic()
        {
            var prevMusics = _sourceMedia.Values.FirstOrDefault(s => s.isMusic);

            return prevMusics;
        }

        private IEnumerator DoFadeAfterDelay(AudioSource audioSource, float duration, float targetVolume, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (audioSource == null)
            {
                yield break;
            }

            audioSource.Play();
            StartCoroutine(WaitForPlayFinished(audioSource));
            StartCoroutine(DoFade(audioSource, duration, targetVolume));
        }

        private IEnumerator DoFade(AudioSource audioSource, float duration, float targetVolume, Action callback = null)
        {
            if (audioSource == null)
            {
                callback?.Invoke();
                yield break;
            }

            float currentTime = 0;
            float start = audioSource.volume;

            while (currentTime < duration)
            {
                currentTime += Time.deltaTime;
                if (audioSource == null)
                {
                    callback?.Invoke();
                    yield break;
                }
                audioSource.volume = Mathf.Lerp(start, targetVolume, currentTime / duration);
                yield return null;
            }

            callback?.Invoke();
        }

        private void OnActiveSceneChanged(Scene arg0, Scene arg1)
        {
            var playingMusic = _sourceMedia.Values.Where(s => s.isMusic && s.source.isPlaying).Select(s => s.audioClipName).ToList();
            foreach (var audioLibrary in audioLibraries)
            {
                audioLibrary.DestroyPoolItemsExceptList(AudioLibrary.AudioClipLifeTime.DestroyOnSceneChange, playingMusic);
            }
        }

        private void ScanForEndedSources()
        {
            var model = _sourceMedia.Values.Where(s => !s.onPause && s.source != null && !s.source.isPlaying).ToList();

            foreach (var s in model)
            {
                _sourceMedia.Remove(s.audioId);
                SmartDestroy(s.source);
            }

            var clipNames = model.Select(s => s.audioClipName).ToList();
            foreach (var audioLibrary in audioLibraries)
            {
                audioLibrary.DestroyPoolItemsInList(AudioLibrary.AudioClipLifeTime.DestroyAfterPlay, clipNames);
            }
        }

        private IEnumerator FadeMusicOnSeconds(float duration)
        {
            audioMixer.GetFloat(MUSIC_VOLUME_EXPOSED_NAME, out float storedVolume);
            float currentTime = 0;
            float fadedVolume = Mathf.Log10(_musicVolume.value * fadedVolumeRatio) * 20;
            float originVolume = Mathf.Log10(_musicVolume.value) * 20;

            while (currentTime < fadeMusicDuration)
            {
                currentTime += Time.deltaTime;
                audioMixer.SetFloat(MUSIC_VOLUME_EXPOSED_NAME, Mathf.Lerp(storedVolume, fadedVolume, currentTime / fadeMusicDuration));
                yield return null;
            }

            yield return new WaitForSeconds(duration);

            currentTime = 0;
            while (currentTime < fadeMusicDuration)
            {
                currentTime += Time.deltaTime;
                audioMixer.SetFloat(MUSIC_VOLUME_EXPOSED_NAME, Mathf.Lerp(fadedVolume, originVolume, currentTime / fadeMusicDuration));
                yield return null;
            }
        }

        private AudioLibrary GetAudioLibraryByMusicClip(string clipName)
        {
            var audioLibrary = audioLibraries.FirstOrDefault(l => l.ContainMusic(clipName));
            if (audioLibrary == null)
            {
                Debug.LogWarning($"Can't find clip {clipName} in audio libraries");
            }

            return audioLibrary;
        }

        private AudioLibrary GetAudioLibraryBySoundClip(string clipName)
        {
            if (string.IsNullOrEmpty(clipName))
            {
                return null;
            }
            var audioLibrary = audioLibraries.FirstOrDefault(l => l.ContainSoundName(clipName));
            if (audioLibrary == null)
            {
                Debug.LogWarning($"Can't find clip {clipName} in audio libraries");
            }

            return audioLibrary;
        }

        private AudioLibrary GetAudioLibraryByReference(AssetReference clipReference)
        {
            if (clipReference == null || string.IsNullOrEmpty(clipReference.AssetGUID))
            {
                return null;
            }
            var audioLibrary = audioLibraries.FirstOrDefault(l => l.ContainSoundReference(clipReference));
            if (audioLibrary == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning($"Can't find clip {clipReference.editorAsset.name} in audio libraries");
#else
                Debug.LogWarning($"Can't find clip {clipReference.SubObjectName} in audio libraries");
#endif
            }

            return audioLibrary;
        }

        private AudioSourceData GetSourceData(int audioId)
        {
            return !_sourceMedia.ContainsKey(audioId) ? null : _sourceMedia[audioId];
        }

        private void SmartDestroy(Component obj)
        {
            if (obj == null)
            {
                return;
            }
            if (obj.gameObject == _sounds || obj.gameObject == _musics)
            {
                Destroy(obj);
            }
            else
            {
                Destroy(obj.gameObject);
            }
        }

        #endregion Utils

        #region Classes

        //Source - https://github.com/hexgrimm/Audio/blob/master/AudioController.cs
        internal class AudioSourceData
        {
            public int audioId;
            public string audioClipName;
            public AudioSource source;
            public bool isMusic;
            public float requestedVolume;
            public bool onPause;
        }

        internal class AudioPresenter : MonoBehaviour
        {
            [FormerlySerializedAs("AudioListener")] public AudioListener audioListener;
        }

        #endregion Classes
    }
}