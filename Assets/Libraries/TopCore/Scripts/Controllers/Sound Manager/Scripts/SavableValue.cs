using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace TopCore.Audio
{
    [Serializable]
    public sealed class SavableValue<T>
    {
        private readonly string _playerPrefsPath;
        private T _value;
        private bool _loaded;

        public event Action OnChanged = () => { };

        public T value
        {
            get
            {
                if (!_loaded)
                {
                    LoadFromPrefs();
                    _loaded = true;
                }

                return _value;
            }
            set
            {
                prevValue = _value;
                _value = value;
                SaveToPrefs();
                OnChanged.Invoke();
            }
        }

        public T prevValue { get; private set; }

        public SavableValue(string playerPrefsPath, T defaultValue = default)
        {
            if (string.IsNullOrEmpty(playerPrefsPath))
            {
                throw new Exception("empty playerPrefsPath in saveableValue");
            }

            _playerPrefsPath = playerPrefsPath;

            _value = defaultValue;
            prevValue = defaultValue;
        }

        private void LoadFromPrefs()
        {
            if (!PlayerPrefs.HasKey(_playerPrefsPath))
            {
                SaveToPrefs();
                return;
            }

            string stringToDeserialize = PlayerPrefs.GetString(_playerPrefsPath, "");

            byte[] bytes = Convert.FromBase64String(stringToDeserialize);
            var memoryStream = new MemoryStream(bytes);
            var bf = new BinaryFormatter();
            if (!memoryStream.CanRead || memoryStream.Length == 0)
            {
                _value = default;
            }
            else
            {
                _value = (T)bf.Deserialize(memoryStream);
            }
        }

        private void SaveToPrefs()
        {
            var memoryStream = new MemoryStream();
            var bf = new BinaryFormatter();
            bf.Serialize(memoryStream, _value);
            string stringToSave = Convert.ToBase64String(memoryStream.ToArray());

            PlayerPrefs.SetString(_playerPrefsPath, stringToSave);
        }
    }
}