using System;

namespace TopCore
{
    /// <summary>
    ///     LocWrapper v.1.0.0 | 01.01.2023
    ///     Простейший враппер для облегчения использования локализации в коде.
    /// </summary>
    public static class LocWrapper
    {
        public static event Action EventLanguageChanged;

        public static void Init()
        {
#if USE_I2_LOCALIZATION
            I2.Loc. LocalizationManager.OnLocalizeEvent += CallEventLanguageChanged;
#endif
        }

        public static void Destroy()
        {
#if USE_I2_LOCALIZATION
            I2.Loc. LocalizationManager.OnLocalizeEvent -= CallEventLanguageChanged;
#endif
        }

        public static string GetTranslation(string term)
        {
#if USE_I2_LOCALIZATION
            return I2.Loc.LocalizationManager.GetTranslation(term);
#else
            return term;
#endif
        }

        private static void CallEventLanguageChanged()
        {
            EventLanguageChanged?.Invoke();
        }
    }
}