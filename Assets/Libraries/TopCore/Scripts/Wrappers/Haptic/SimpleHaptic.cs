// ReSharper disable UnusedMember.Global

namespace TopCore
{
    /// <summary>
    ///     SimpleHaptic v.1.0.1 | 01.01.2023
    ///     Обертка над TapticFeedback для реализации вибрации на мобильных устройствах
    /// </summary>
    /// History
    /// v.1.0.1 [02.02.2024] - Добавил метод IsHapticEnabled (в дальнйшем его допишем на считывание сохранений)
    public static class SimpleHaptic
    {
        private static SaveBox _saveBox;

        public static void Vibrate(VibrateType vibrateType)
        {
#if !UNITY_WEBGL
            if (!IsHapticEnabled())
            {
                return;
            }
            TriggerHaptic(vibrateType.ToString().ToLower());
#endif
        }

        public static void TriggerHaptic(string type)
        {
            if (type == "warning")
            {
                Taptic.Warning();
            }
            else if (type == "failure")
            {
                Taptic.Failure();
            }
            else if (type == "success")
            {
                Taptic.Success();
            }
            else if (type == "light")
            {
                Taptic.Light();
            }
            else if (type == "medium")
            {
                Taptic.Medium();
            }
            else if (type == "heavy")
            {
                Taptic.Heavy();
            }
            else if (type == "default")
            {
                Taptic.Default();
            }
            else if (type == "vibrate")
            {
                Taptic.Vibrate();
            }
            else if (type == "selection")
            {
                Taptic.Selection();
            }
        }

        private static bool IsHapticEnabled()
        {
            _saveBox = SaveBoxLoader.Load(_saveBox);
            return _saveBox.enableVibro;
        }
    }

    public enum VibrateType
    {
        None = 0,
        Warning = 1,
        Failure = 2,
        Success = 3,
        Light = 4,
        Medium = 5,
        Heavy = 6,
        Default = 7,
        Vibrate = 8,
        Selection = 9,
    }
}