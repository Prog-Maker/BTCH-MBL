using System;
using System.Threading;
using Anthill.Inject;
using Cysharp.Threading.Tasks;
using I2.Loc;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class BubbleTextController : IController
    {
        public event Action onHideComplete;

        #region Prviate Variables

        private BubbleTextView _view;
        private Action _onHideCallback;
        private CancellationTokenSource _hideToken;

        #endregion Prviate Variables

        #region Getters / Setters

        [Inject]
        private Game _game;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<BubbleTextView>("UI/BubbleTextView/BubbleTextView", _game.canvas.transform);
            _view.Hide(true);
            _view.OnHideComplete += OnHideHandler;
            LocalizationManager.OnLocalizeEvent += HideBubble;
        }

        public void Init() { }

        public void Show(Vector3 position)
        {
            CancelHide();
            _view.Show(position);
        }

        public void Show(Vector2 position)
        {
            CancelHide();
            _view.Show(position);
        }

        public BubbleTextController Show(Transform target, Vector2 offset)
        {
            CancelHide();
            _view.Show(target, offset);
            return this;
        }

        public BubbleTextController Show(Transform target)
        {
            CancelHide();
            _view.Show(target, Vector2.zero);
            return this;
        }

        public void Show(bool instant = false)
        {
            _view.Show(Vector3.zero);
        }

        public async void Hide(float delay, bool instant = false)
        {
            _hideToken = new CancellationTokenSource();
            bool isCanceled = await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: _hideToken.Token).SuppressCancellationThrow();
            if (isCanceled)
            {
                return;
            }

            _hideToken.Dispose();
            _hideToken = null;
            _view.Hide(instant);
        }

        public void Hide(bool instant = false)
        {
            //Debug.Log("BubbleTextController: Hide");
            _view.Hide(instant);
        }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        #endregion IController Implementation

        #region Public Methods

        public BubbleTextController SetText(string text)
        {
            _view.SetText(text);
            return this;
        }

        public BubbleTextController SetFont(int fontSize, Color fontColor, FontStyles fontStyles)
        {
            _view.SetFont(fontSize, fontColor, fontStyles);
            return this;
        }

        public BubbleTextController SetFontSize(int fontSize)
        {
            _view.SetFontSize(fontSize);
            return this;
        }

        public BubbleTextController SetFontColor(Color fontColor)
        {
            _view.SetFontColor(fontColor);
            return this;
        }

        public BubbleTextController SetFontStyles(FontStyles fontStyles)
        {
            _view.SetFontStyles(fontStyles);
            return this;
        }

        public BubbleTextController SetBubbleSide(BubbleSideEnum side)
        {
            _view.SetBubbleSide(side);
            return this;
        }

        public BubbleTextController Reset()
        {
            _view.Reset();
            return this;
        }

        public BubbleTextController OnHide(Action callback)
        {
            _onHideCallback = callback;
            return this;
        }

        public bool IsVisible()
        {
            return _view.isVisible;
        }

        #endregion Public Methods

        private void HideBubble()
        {
            if (_view.isVisible)
            {
                Hide(true);
            }
        }

        private void CancelHide()
        {
            if (_hideToken == null)
            {
                return;
            }

            _hideToken.Cancel();
            _hideToken.Dispose();
            _hideToken = null;
        }

        #region Event Handlers

        private void OnClickHandler() { }

        private void OnHideHandler()
        {
            onHideComplete?.Invoke();
            _onHideCallback?.Invoke();
            _onHideCallback = null;
        }

        #endregion Event Handlers
    }
}