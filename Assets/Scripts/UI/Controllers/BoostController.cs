using Anthill.Inject;
using StandaloneHumster;
using System;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class BoostController : IController
    {
        public event Action EventAddTime;

        #region Private Variables
        private BoostData _boostData;
        #endregion

        #region Getters / Setters
        public BoostView view { get; private set; }

        [Inject] private Game _game;

        [Inject] private GameIapManager _gameIapManager;
        public bool isVisible => view.IsShowing || view.IsVisible;

        #endregion Getters / Setters

        #region IController Implementation
        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<BoostView>("UI/BoostView/BoostView", _game.canvas.transform);
            view.HideView();
        }

        public void Init()
        {
            _boostData = Settings.Get<BoostData>();
            view.SetBoostData(_boostData);
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            view.Show(instant);
            UpdateProressText();
            UpdateProgressBar();
            UpdateAddButtonState();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            view.Hide(instant);
        }

        #endregion IController Implementation

        #region Public Methods
        public void UpdateProressText()
        {
            view.UpdateProgressText();
        }

        public void UpdateProgressBar()
        {
            view.UpdateProgressBar();
        }
        #endregion

        #region Private Methods
        private void AddHandlers()
        {
            view.EventClose += CLoseHnadler;
            view.EventAddHours += AddTimeHandler;
        }

        private void RemoveHandlers()
        {
            view.EventClose -= CLoseHnadler;
            view.EventAddHours -= AddTimeHandler;
        }

        private void UpdateAddButtonState()
        {
            if (AdWrapper.rewarded.IsReady)
            {
                view.UpdateAddButtonInteractableState(true);
            }
            else
            {
                view.UpdateAddButtonInteractableState(false);
                AdWrapper.rewarded.OnReady(() => view.UpdateAddButtonInteractableState(true));
            }
        }

        private void AddHours()
        {
            _boostData.AddTime();
            view.UpdateView();

            UpdateAddButtonState();
            EventAddTime?.Invoke();
        }
        #endregion Private Methods

        #region Event Handlers
        private void CLoseHnadler()
        {
            view.Hide();
        }

        private void AddTimeHandler()
        {
            if (AdWrapper.rewarded.IsReady)
            {
                bool isRewarded = false;

                AdWrapper.rewarded.ClearCallbacks()
                                  .OnSuccess(() =>
                                  {
                                      isRewarded = true;
                                  })
                                  .OnClosed(() =>
                                  {
                                      if (isRewarded)
                                      {
                                          AddHours();
                                      }
                                  })
                                  .Show("addHours");
            }
        }
        #endregion
    }
}