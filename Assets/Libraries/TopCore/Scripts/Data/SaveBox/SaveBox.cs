using System;
using System.Collections.Generic;
using Anthill.Prefs;

namespace TopCore
{
    /// <summary>
    ///     Это модель данных для базового сохранения. Модель данных представляет собой набор полей
    ///     которые могут быть сохранены или загружены из PlayerPrefs.
    ///     Для загрузки/сохранения данных используйте класс SaveBoxLoader.
    ///     Вы можете добавить сюда любое количество необходимых дополнительных полей. Пометьте поля
    ///     аттрибутом PlayerPrefs чтобы они сериализовались в PlayerPrefs.
    /// </summary>
    public class SaveBox
    {
        [PlayerPrefs("enableSounds")]
        public bool enableSounds = true;

        [PlayerPrefs("enableMusic")]
        public bool enableMusic = true;

#if UNITY_IOS
		[PlayerPrefs("enableVibro")]
		public bool enableVibro = true;
#else

        [PlayerPrefs("enableVibro")]
        public bool enableVibro = false;
#endif

        [PlayerPrefs("displayLevelIndex")]
        public int displayLevelIndex;

        [PlayerPrefs("isShowBattleText")]
        public bool isShowBattleText = true;

        [PlayerPrefs("completedTutorials")]
        public string[] completedTutorials = Array.Empty<string>();
    }
}