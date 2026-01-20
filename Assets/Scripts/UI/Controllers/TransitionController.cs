using System;
using Anthill.Inject;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class TransitionController : IController
    {
        /// <summary>
        ///     Событие возникающее когда анимация появления перехода закончилась.
        /// </summary>
        public event Action EventShowComplete;

        /// <summary>
        ///     Событие возникающее когда анимация исчезновения перехода закончилась.
        /// </summary>
        public event Action EventHideComplete;

        #region Prviate Variables

        private TransitionView _view;
        private Action _finishShowingCallback;
        private Action _finishHidingCallback;
        public bool isVisible => _view.gameObject.activeSelf && (_view.IsVisible || _view.IsShowing);

        #endregion Prviate Variables

        #region Getters / Setters

        [Inject] public Game game { get; set; }

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            _view = ObjectFactory.Create<TransitionView>("UI/TransitionView/TransitionView", game.canvas.transform);
            _view.HideView(true);
        }

        public void Show(bool instant = false)
        {
            //Debug.Log($"TransitionController: Show");
            _view.OnShowComplete(() =>

            {
                EventShowComplete?.Invoke();
                _finishShowingCallback?.Invoke();
                _finishShowingCallback = null;
            }).Show(instant);
        }

        public void Hide(bool instant = false)
        {
            //Debug.Log($"TransitionController: Hide isVisible = {isVisible}");
            if (!isVisible)
            {
                return;
            }

            _view.OnHideComplete(() =>
            {
                EventHideComplete?.Invoke();
                _finishHidingCallback?.Invoke();
                _finishHidingCallback = null;
            }).Hide(instant);
        }

        public void Init() { }

        public void Destroy()
        {
            Object.Destroy(_view.gameObject);
            _view = null;
        }

        #endregion IController Implementation

        public TransitionController ShowAnimationPanel(bool value)
        {
            _view.ShowAnimationPanel(value);
            return this;
        }

        public TransitionController SetBackgroundColor(Color color)
        {
            _view.SetBackgroundColor(color);
            return this;
        }

        public TransitionController SetBackgroundSprite(Sprite sprite)
        {
            _view.SetBackgroundSprite(sprite);
            return this;
        }

        public TransitionController SetText(string text)
        {
            _view.SetText(text);
            return this;
        }

        /// <summary>
        ///     Отображает прелоадер с анимацией появления/исчезновения.
        /// </summary>
        /// <param name="aVisible">Видимость прелоадера.</param>
        public TransitionController ShowPreloader(bool aVisible)
        {
            Debug.Assert(_view.preloader == null, "No preloader in the Transition screen.");
            if (aVisible)
            {
                _view.preloader.Show();
            }
            else
            {
                _view.preloader.Hide();
            }

            return this;
        }

        /// <summary>
        ///     Отображает моментально прелоадер, без его анимации появления/исчезновения.
        /// </summary>
        /// <param name="aVisible">Видимость прелоадера.</param>
        public TransitionController ShowPreloaderImmediately(bool aVisible)
        {
            Debug.Assert(_view.preloader == null, "No preloader in the Transition screen.");
            if (aVisible)
            {
                _view.preloader.Show(false);
            }
            else
            {
                _view.preloader.Hide(false);
            }

            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый обратный вызов на событие завершения анимации появления.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        public TransitionController OnShowComplete(Action aCallback)
        {
            _finishShowingCallback = aCallback;
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый обратный вызов на событие завершения анимации исчезновения.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        public TransitionController OnHideComplete(Action aCallback)
        {
            _finishHidingCallback = aCallback;
            return this;
        }
    }
}