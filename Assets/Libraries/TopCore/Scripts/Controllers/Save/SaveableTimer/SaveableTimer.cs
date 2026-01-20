#define USE_GLOBAL_TIMER

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     VectorExtensions v.1.0.0 | 18.01.2024
    /// </summary>
    /// History
    /// v.1.0.1 08.06.2024 Rename IsActiveTimer to IsTimerActive
    /// v.1.0.2 08.06.2024 Add OnStart event
    public class SaveableTimer : MonoBehaviour
    {
        #region Inner Classes

        [Serializable]
        public class ActiveTimers
        {
            public List<Timer> timers = new();
        }

        [Serializable]
        public class Timer
        {
            public bool isActive;
            public string name;
            public long startTime;
            public float duration;
            public bool isLooped;
            public int loopsCompleted;

            public Timer(string name, float duration, bool isLooped)
            {
                this.name = name;
                this.duration = duration;
                this.isLooped = isLooped;
                startTime = GetWorldTime();
                isActive = true;
                loopsCompleted = 0;
            }

            public long GetWorldTime()
            {
#if USE_GLOBAL_TIMER
                return GlobalTime.now.Ticks;
#else
                return DateTime.Now.Ticks;
#endif
            }

            public long GetFireTime()
            {
                return new DateTime(startTime).Add(TimeSpan.FromSeconds(duration)).Ticks;
            }

            public float GetTimeElapsed()
            {
                return (float)TimeSpan.FromTicks(GetWorldTime() - startTime).TotalSeconds;
            }

            public float GetTimeRemaining()
            {
                return duration - GetTimeElapsed();
            }
        }

        #endregion Inner Classes

        private const string TIMERS_PREF_NAME = "timers";

        public static bool isInitialized { get; private set; }

        public static event Action<string> OnStart;
        public static event Action<string> OnComplete;
        public static event Action<string, float> OnUpdate;

        //protected Dictionary<string, int> timersOfflineData = new();

        private static SaveableTimer _instance;

        private ActiveTimers _activeTimers;
        private bool _needCleanUp;
        //private bool _justLoaded = true;

        private void Awake()
        {
            LoadTimers();
            Init();
        }

        #region Public methods

        public static void Init()
        {
            InitTimerManager();
            isInitialized = true;
        }

        public static bool IsTimerActive(string timerName)
        {
            return _instance._activeTimers.timers.Any(t => t.name == timerName);
        }

        public static float GetTimeRemaining(string timerName)
        {
            var timer = _instance._activeTimers.timers.FirstOrDefault(t => t.name == timerName);
            return timer?.GetTimeRemaining() ?? 0f;
        }

        public static void StartTimer(string timerName, float duration, bool isLooped = true)
        {
            StopTimer(timerName);
            var newTimer = new Timer(timerName, duration, isLooped);
            _instance._activeTimers.timers.Add(newTimer);
            _instance.SaveTimers();

            OnStart?.Invoke(newTimer.name);
        }

        public static void StopTimer(string timerName)
        {
            _instance.CancelTimer(timerName);
        }

        public static int GetLoopsCompletedCount(string timerName)
        {
            return _instance.GetLoopsCompletedCountInner(timerName);
        }

        private int GetLoopsCompletedCountInner(string timerName)
        {
            var timer = _activeTimers.timers.FirstOrDefault(t => t.name == timerName);
            if (timer == null)
            {
                return 0;
            }

            return timer.loopsCompleted;
        }

        #endregion Public methods

        #region Private methods

        private static void InitTimerManager()
        {
            if (_instance != null)
            {
                return;
            }

            _instance = FindObjectOfType<SaveableTimer>();
            if (_instance == null)
            {
                _instance = new GameObject(nameof(SaveableTimer)).AddComponent<SaveableTimer>();
            }

            DontDestroyOnLoad(_instance.transform.root.gameObject);
        }

        private void LoadTimers()
        {
            string saveString = PlayerPrefsHelper.GetString(TIMERS_PREF_NAME);
            _activeTimers = JsonUtility.FromJson<ActiveTimers>(saveString) ?? new ActiveTimers();
        }

        private void SaveTimers()
        {
            string saveData = JsonUtility.ToJson(_activeTimers);
            PlayerPrefsHelper.Save(TIMERS_PREF_NAME, saveData);
        }

        private void CancelTimer(string timerName)
        {
            var timers = _activeTimers.timers.Where(t => t.name == timerName);
            foreach (var timer in timers)
            {
                timer.isActive = false;
            }

            _needCleanUp = true;
        }

        private void DeleteInactiveTimers()
        {
            _needCleanUp = false;
            var timers = _activeTimers.timers.Where(t => !t.isActive).ToList();
            if (timers.Count <= 0)
            {
                return;
            }

            foreach (var timer in timers)
            {
                _activeTimers.timers.Remove(timer);
            }

            SaveTimers();
        }

        private void Update()
        {
            if (_activeTimers == null || _activeTimers.timers.Count == 0)
            {
                return;
            }

            foreach (var timer in _activeTimers.timers)
            {
                OnUpdate?.Invoke(timer.name, timer.GetTimeRemaining());

                if (!(timer.GetWorldTime() >= timer.GetFireTime()))
                {
                    continue;
                }

                int completeLoopsCount = Mathf.FloorToInt(timer.GetTimeElapsed() / timer.duration);
                //if (_justLoaded)
                //{
                //    timersOfflineData.TryAdd(timer.name, completeLoopsCount);
                //}

                Debug.Log($"SaveableTimer: Update completeLoopsCount = {completeLoopsCount} timer.isLooped = {timer.isLooped}");
                if (timer.isLooped)
                {
                    long completedLoopsDuration = TimeSpan.FromSeconds(completeLoopsCount * timer.duration).Ticks;
                    long deltaTime = timer.GetWorldTime() - (timer.startTime + completedLoopsDuration);
                    timer.startTime = timer.GetWorldTime() - deltaTime;
                    timer.loopsCompleted += completeLoopsCount;
                    SaveTimers();
                }
                else
                {
                    StopTimer(timer.name);
                }

                Debug.Log($"SaveableTimer: Update completeLoopsCount = {completeLoopsCount}");
                for (int i = 0; i < completeLoopsCount; i++)
                {
                    OnComplete?.Invoke(timer.name);
                }
            }

            //_justLoaded = false;
            if (_needCleanUp)
            {
                DeleteInactiveTimers();
            }
        }

        #endregion Private methods
    }
}