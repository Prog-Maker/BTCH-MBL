using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if USE_I2_LOCALIZATION
using I2.Loc;
#endif

namespace TopCore.UI
{
    public class TransitionView : UIView
    {
        public event Action EventShowComplete;
        public event Action EventHideComplete;

        #region Public Variables

        public PreloaderView preloader;
#if USE_I2_LOCALIZATION
        public string defaultTextTerm = "Labels/Loading";
#else
        public string defaultText = "Loding...";
#endif
        public GameObject animationPanel;
        public Image background;
        public TMP_Text text;

        #endregion Public Variables

        #region Private Variables

        private Color _backgroundColor;
        private Sprite _backgroundSprite;

        private Action _showFinishCallback;
        private Action _hideFinishCallback;

        #endregion Private Variables

        #region Unity Calls

        protected override void Awake()
        {
            base.Awake();
            _backgroundColor = background.color;
            _backgroundSprite = background.sprite;
        }

        private void Start()
        {
            ResetText();
        }

        #endregion Unity Calls

        #region Public Methods

        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
        }

        public void Hide(bool instant = false)
        {
            HideView(instant);
        }

        public TransitionView OnShowComplete(Action aCallback)
        {
            _showFinishCallback = aCallback;
            return this;
        }

        public TransitionView OnHideComplete(Action aCallback)
        {
            _hideFinishCallback = aCallback;
            return this;
        }

        public void ShowAnimationPanel(bool value)
        {
            animationPanel.SetActive(value);
        }

        public void SetBackgroundColor(Color color)
        {
            background.color = color;
        }

        public void SetBackgroundSprite(Sprite sprite)
        {
            background.sprite = sprite;
        }

        public void SetText(string aText)
        {
            text.text = aText;
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            showBehavior.OnFinished += ShowComplete;
            hideBehavior.OnFinished += HideComplete;
        }

        private void RemoveHandlers()
        {
            showBehavior.OnFinished -= ShowComplete;
            hideBehavior.OnFinished -= HideComplete;
        }

        private void ResetText()
        {
            if (!text)
            {
                return;
            }
#if USE_I2_LOCALIZATION
            text.text = LocalizationManager.GetTermTranslation(defaultTextTerm);
#else
            text.text = defaultText;
#endif
        }

        #endregion Private Methods

        #region Handlers

        private void ShowComplete()
        {
            EventShowComplete?.Invoke();
            _showFinishCallback?.Invoke();
            _showFinishCallback = null;
        }

        private void HideComplete()
        {
            EventHideComplete?.Invoke();
            _hideFinishCallback?.Invoke();
            _hideFinishCallback = null;
            ShowAnimationPanel(true);
            background.color = _backgroundColor;
            background.sprite = _backgroundSprite;
            ResetText();
            RemoveHandlers();
        }

        #endregion Handlers
    }
}