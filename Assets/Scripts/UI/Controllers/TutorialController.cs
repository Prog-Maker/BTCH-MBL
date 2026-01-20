using Anthill.Inject;
using CodeBase.Types;
using StandaloneHumster;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class TutorialController : IController
    {
        #region Prviate Variables

        private TutorialData _tutorialData;
        private MineController _mineСontroller;

        #endregion Prviate Variables

        #region Getters / Setters

        public TutorialView view { get; private set; }

        [Inject] public Game game { get; set; }
        public bool isVisible => view.IsShowing || view.IsVisible;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<TutorialView>("UI/TutorialView/TutorialView", game.canvas.transform);
            view.Hide();
        }

        public void Init()
        {
            _tutorialData = Settings.Get<TutorialData>();
            _mineСontroller = Menu.Get<MineController>();
            _mineСontroller.EventOnShow += ShowHandler;
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
            _mineСontroller.EventOnShow -= ShowHandler;
            _mineСontroller = null;
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            _tutorialData.ResetTutorial();
            view.SetTutorialData(_tutorialData).Show();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            view.Hide();
        }

        #endregion IController Implementation

        #region Public Methods

        public void ShowTutorial(TutorialType tutorialType)
        {
            if (!_tutorialData.isShowed && _tutorialData.showTutorial)
            {
                _tutorialData.SetShowed();
                _tutorialData.currentTutorialType = tutorialType;
                Show();
            }
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            view.EventNextClick += NextClickHandler;
            view.EventPlayNowClick += PlayNowClickHandler;
            view.EventSkip += PlayNowClickHandler;
            InputManager.EventSwipe += SwipeHandler;
        }

        private void RemoveHandlers()
        {
            view.EventNextClick -= NextClickHandler;
            view.EventPlayNowClick -= PlayNowClickHandler;
            view.EventSkip -= PlayNowClickHandler;
            InputManager.EventSwipe -= SwipeHandler;

        }



        #endregion Private Methods

        #region Event Handlers

        private void NextClickHandler()
        {
            _tutorialData.NextStep();
            view.UpdateView();
        }

        private void PlayNowClickHandler()
        {
            Hide();
        }

        private void ShowHandler()
        {
            ShowTutorial(TutorialType.MineCrypto);
        }

        private void SwipeHandler(Swipe swipedirection, Vector2 swipevelocity, Vector2 firstpressposition)
        {
            if (swipedirection == Swipe.Left)
            {
                NextClickHandler();
            }
            if (swipedirection == Swipe.Right)
            {
                _tutorialData.PrevStep();
                view.UpdateView();
            }
        }

        #endregion Event Handlers
    }
}