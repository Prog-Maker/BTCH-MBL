// ReSharper disable UnusedMember.Global
using System;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     SaveableScriptable v.1.2.0 | 18.01.2024
    ///     Сохраняет свойства класса с аттрибутом в PlayerPrefs
    /// </summary>
    /// History
    /// v.1.3.0 24.03.2024 -  добавлена поддержка сохранения class в json
    public class SaveableScriptable : ScriptableObject
    {
        public event Action EventDataChanged;
        public static event Action EventReload;

        [NonSerialized] public bool manualSave;
        protected string keyPrefix => GetSaveName();

        [NonSerialized] protected bool loaded;

        protected readonly GameSaver gameSaver = new(new AttributeSaver());

        protected virtual void Awake()
        {
#if !UNITY_EDITOR
			if (loaded)
			{
				return;
			}
            Load();
            Initialize();
            EventReload += Reload;
            loaded = true;
#endif
        }

        protected virtual void OnEnable()
        {
#if UNITY_EDITOR
            if (loaded)
            {
                return;
            }

            Load();
            Initialize();
            EventReload += Reload;
            loaded = true;
#endif
        }

        public static void Clear()
        {
            EventReload?.Invoke();
        }

        public virtual void SaveManual()
        {
            gameSaver.Save(this, keyPrefix);
        }

        protected virtual void Initialize() { }

        protected virtual void Load()
        {
            gameSaver.Load(this, keyPrefix);
        }

        protected void CallDataChangedEvent()
        {
            EventDataChanged?.Invoke();
        }

        protected virtual void Save()
        {
            if (!manualSave)
            {
                //Debug.Log($"SaveableScriptable: Save name = {name}");
                gameSaver.Save(this, keyPrefix);
            }
        }

        private void Reload()
        {
            gameSaver.Load(this, keyPrefix);
            EventDataChanged?.Invoke();
        }

        protected virtual string GetSaveName()
        {
            return name;
        }
    }
}