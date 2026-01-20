using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class LockScreenView : UIView
    {
        public Image lockImage;
        public TMP_Text lockText;

        private bool _textEnabled;
        private bool _colorChanged;

        #region Public Methods

        public void Show()
        {
            if (!_colorChanged)
            {
                lockImage.color = Color.white.GetChangedAlpha(0f);
            }

            lockText.gameObject.SetActive(_textEnabled);
            ShowView(true);
        }

        public void Hide()
        {
            HideView(true);
            _textEnabled = false;
            _colorChanged = false;
        }

        public void SetLockText(string text)
        {
            lockText.gameObject.SetActive(true);
            lockText.text = text;
            _textEnabled = true;
        }

        public void SetLockImageColor(Color color)
        {
            lockImage.color = color;
            _colorChanged = true;
        }

        #endregion Public Methods
    }
}