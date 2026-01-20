using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     ProgressBarBase v.1.0.0 | 01.01.2023
    ///     Базовый класс универсального прогресс бара
    /// </summary>
    public abstract class ProgressBarBase : MonoBehaviour
    {
        public bool hideWhenFull { get; set; }

        #region Unity Calls

        private void OnDisable()
        {
            KillTweens();
        }

        private void OnDestroy()
        {
            KillTweens();
        }

        #endregion Unity Calls

        #region Public Methods

        public abstract ProgressBarBase Show();

        public abstract ProgressBarBase Hide();

        public abstract ProgressBarBase ResetBar();

        public abstract ProgressBarBase ShowProgressText(bool value);

        public abstract ProgressBarBase SetName(string text);

        public abstract ProgressBarBase SetValue(float value, bool instant = false);

        public abstract ProgressBarBase SetValue(int current, int max, bool instant = false);

        public abstract ProgressBarBase SetColor(Color color);

        #endregion Public Methods

        #region Private Methods

        protected abstract void KillTweens();

        #endregion Private Methods
    }
}