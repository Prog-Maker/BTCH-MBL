using NaughtyAttributes;
using StandaloneHumster;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class DialogView : UIView
    {
        #region Inner Classes

        [Serializable]
        public class DialogLayoutSelectOption
        {
            public RectTransform optionsContainer;
            public OptionSelectElement optionSelectElementPrefab;
        }

        [Serializable]
        public class DialogLayoutDescription
        {
            public TMP_Text descriptionText;
            public TMP_Text dialogText;
        }

        [Serializable]
        public class DialogLayot
        {
            public DialogLayotName layoutName;
            public GameObject container;
            public float contentHeight;
            [ShowIf(nameof(layoutName), DialogLayotName.SelectOption)][AllowNesting] public DialogLayoutSelectOption dialogLayoutSelectOption;
            [ShowIf(nameof(layoutName), DialogLayotName.Description)][AllowNesting] public DialogLayoutDescription dialogLayoutDescription;
            public DialogButton[] buttons;

            public void SetDialogText(string text)
            {
                switch (layoutName)
                {
                    case DialogLayotName.None:
                        break;
                    case DialogLayotName.SelectOption:
                        break;
                    case DialogLayotName.Description:
                        dialogLayoutDescription.dialogText.text = text;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            public void SetDescriptionText(string text)
            {
                switch (layoutName)
                {
                    case DialogLayotName.None:
                        break;
                    case DialogLayotName.SelectOption:
                        break;
                    case DialogLayotName.Description:
                        dialogLayoutDescription.descriptionText.text = text;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        [Serializable]
        public class DialogButton
        {
            public event Action EventClick;

            public Button button;
            public Image buttonImage;
            public TMP_Text buttonText;
            public ButtonEffects buttonEffects;
            public ButtonAdsPreloader buttonAdsPreloader;
            public Action callback;

            public void AddHandlers()
            {
                button.onClick.AddListener(ClickHandler);
            }

            public void RemoveHandlers()
            {
                button.onClick.RemoveListener(ClickHandler);
            }

            private void ClickHandler()
            {
                callback?.Invoke();
                EventClick?.Invoke();
            }
        }

        #endregion Inner Classes

        #region Events

        public event Action EventClose;

        #endregion Events

        #region Public Variables

        public Button hideButton;
        public Button closeButton;

        public TMP_Text titleText;
        public SlidePanelElement slidePanel;
        public DialogLayot[] dialogLayots;


        public Toggle toggle;
        public TMP_Text toggleText;

        #endregion Public Variables

        #region Private Variables

        private int _lastButtonIndex;
        private DialogLayot _activeLayot;
        private GameObject _titlePanel;
        private Action<bool> _toggleCallback;

        //Select Options
        private readonly List<OptionSelectElement> _optionSelectElements = new();
        private Action<int> _onOptionSelected;

        #endregion Private Variables

        protected override void Awake()
        {
            base.Awake();
            _titlePanel = titleText.transform.parent.gameObject;
            //ResetDialog();
        }

        private void OnEnable()
        {
            hideBehavior.OnFinished += ResetDialog;
        }

        private void OnDisable()
        {
            hideBehavior.OnFinished -= ResetDialog;
        }

        #region Public Methods

        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            slidePanel.Show(instant);
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            slidePanel.Hide(instant);
        }

        public void SetLayout(DialogLayotName dialogLayout)
        {
            HideAllLayouts();
            _activeLayot = dialogLayots.FirstOrDefault(l => l.layoutName == dialogLayout);
            if (_activeLayot == null)
            {
                throw new NullReferenceException($"Layout {dialogLayout} not found in dialogLayouts.");
            }
            slidePanel.SetContentHeight(_activeLayot.contentHeight);
            _activeLayot.container.SetActive(true);
        }

        public void SetSelectOptions(string[] options, int selectedIndex, Action<int> callback)
        {
            _onOptionSelected = callback;
            SetLayout(DialogLayotName.SelectOption);

            var prefab = _activeLayot.dialogLayoutSelectOption.optionSelectElementPrefab;
            var container = _activeLayot.dialogLayoutSelectOption.optionsContainer;

            _optionSelectElements.Clear();
            container.DestroyChildren();

            for (int i = 0; i < options.Length; i++)
            {
                var optionSelectElement = Instantiate(prefab, container);
                optionSelectElement.Init(i, options[i], i == selectedIndex);
                optionSelectElement.EventClick += SelectOptionHandler;
                _optionSelectElements.Add(optionSelectElement);
            }

            float contentHeight = container.rect.height;
            if (contentHeight == 0)
            {
                contentHeight = container.sizeDelta.y;
            }

            if (contentHeight > 0)
            {
                slidePanel.SetContentHeight(contentHeight);
            }
        }

        public void ShowCloseButton(bool value)
        {
            closeButton.gameObject.SetActive(value);
        }

        public void SetTitleText(string text)
        {
            titleText.text = text;
            _titlePanel.SetActive(true);
        }

        public void SetIcon(Sprite icon)
        {
            CheckLayout();
            //_activeLayot.iconImage.sprite = icon;
        }

        public void SetDialogText(string text)
        {
            CheckLayout();
            _activeLayot.SetDialogText(text);
        }

        public void SetDescription(string text)
        {
            CheckLayout();
            _activeLayot.SetDescriptionText(text);
        }

        public void SetButton(string text, Sprite icon, string clickSound, Action callback)
        {
            CheckLayout();
            if (_lastButtonIndex >= _activeLayot.buttons.Length)
            {
                throw new IndexOutOfRangeException($"Not enought button for index {_lastButtonIndex} in buttons.");
            }

            var buttonText = _activeLayot.buttons[_lastButtonIndex].buttonText;
            buttonText.text = text;
            buttonText.margin = new Vector4(icon == null ? 20 : 100, buttonText.margin.y, buttonText.margin.z, buttonText.margin.w);
            if (_activeLayot.buttons[_lastButtonIndex].buttonImage)
            {
                _activeLayot.buttons[_lastButtonIndex].buttonImage.sprite = icon;
                _activeLayot.buttons[_lastButtonIndex].buttonImage.gameObject.SetActive(icon != null);
            }

            _activeLayot.buttons[_lastButtonIndex].button.gameObject.SetActive(true);
            _activeLayot.buttons[_lastButtonIndex].buttonEffects.overrideClickSound = clickSound;
            if (_activeLayot.buttons[_lastButtonIndex].buttonAdsPreloader)
            {
                _activeLayot.buttons[_lastButtonIndex].buttonAdsPreloader.enabled = false;
            }

            _activeLayot.buttons[_lastButtonIndex].callback = callback;

            _lastButtonIndex++;
        }

        public void SetToggle(bool toggleValue, string text, Action<bool> callback)
        {
            toggle.gameObject.SetActive(true);
            toggle.isOn = toggleValue;
            toggleText.text = text;
            _toggleCallback = callback;
        }

        public void SetButtonAdPreloader(int buttonIndex, bool value)
        {
            if (buttonIndex >= _activeLayot.buttons.Length)
            {
                throw new IndexOutOfRangeException($"Not enought button for index {buttonIndex} in buttons.");
            }

            _activeLayot.buttons[buttonIndex].buttonAdsPreloader.enabled = value;
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            hideButton.onClick.AddListener(CloseHandler);
            closeButton.onClick.AddListener(CloseHandler);
            foreach (var button in _activeLayot.buttons)
            {
                button.AddHandlers();
                button.EventClick += CloseHandler;
            }
        }

        private void RemoveHandlers()
        {
            hideButton.onClick.RemoveListener(CloseHandler);
            closeButton.onClick.RemoveListener(CloseHandler);
            foreach (var button in _activeLayot.buttons)
            {
                button.RemoveHandlers();
                button.EventClick -= CloseHandler;
            }

            foreach (var element in _optionSelectElements)
            {
                element.EventClick -= SelectOptionHandler;
            }
        }

        private void CheckLayout()
        {
            if (_activeLayot == null)
            {
                throw new NullReferenceException("Need set Dialog Layout first.");
            }
        }

        private void ResetDialog()
        {
            //Debug.Log($"ResetDialog");
            foreach (var button in _activeLayot.buttons)
            {
                button.button.gameObject.SetActive(false);
                button.buttonEffects.overrideClickSound = string.Empty;
            }

            _lastButtonIndex = 0;
            _activeLayot = null;
            if (toggle)
            {
                toggle.gameObject.SetActive(false);
            }
        }

        private void HideAllLayouts()
        {
            foreach (var dialogLayot in dialogLayots)
            {
                dialogLayot.container.gameObject.SetActive(false);
            }
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventClose?.Invoke();
            if (_toggleCallback != null)
            {
                _toggleCallback?.Invoke(toggle.isOn);
                _toggleCallback = null;
            }
        }

        private void SelectOptionHandler(int index)
        {
            for (int i = 0; i < _optionSelectElements.Count; i++)
            {
                _optionSelectElements[i].SetSelected(i == index);
            }

            _onOptionSelected?.Invoke(index);
        }

        #endregion Event Handlers
    }

    public enum DialogLayotName
    {
        None = 0,
        SelectOption = 1,
        Description = 2
    }
}