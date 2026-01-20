using Anthill.Inject;
using StandaloneHumster;
using System;
using TopCore.Audio;
using Object = UnityEngine.Object;

namespace TopCore.UI
{
    public class MetafarmPromoController : IController
    {
        public event Action EventRankReached;
        
        #region Private Variables
        private MetafarmData _metafarmData;
        private HamsterController _hamsterController;
        #endregion

        #region Getters / Setters
        public MetafarmPromoView view { get; private set; }

        [Inject] private Game _game;
        [Inject] private GameIapManager _gameIapManager;
        [Inject] private SoundManager _soundManager;
        public bool isVisible => view.IsShowing || view.IsVisible;

        #endregion Getters / Setters

        #region IController Implementation

        public void Create()
        {
            AntInject.Inject(this);
            view = ObjectFactory.Create<MetafarmPromoView>("UI/MetafarmPromoView/MetafarmPromoView", _game.canvas.transform);
            view.HideView(true);
        }

        public void Init() 
        { 
            _metafarmData = Settings.Get<MetafarmData>();
            _hamsterController = Menu.Get<HamsterController>();
            
            _hamsterController.EventRankUp += UpRankHandler;
        }

        public void Destroy()
        {
            Object.Destroy(view.gameObject);
            view = null;

            _hamsterController.EventRankUp -= UpRankHandler;
            _hamsterController = null;
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            view.SetMetafarmData(_metafarmData).Show(instant);

            UpdateVip();
            _soundManager.PlayAudioClip("rank_up");
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            view.Hide(instant);
        }

        #endregion IController Implementation

        #region Private Methods

        private void AddHandlers() 
        {
            view.EventClaimButtonClick += ClaimClickHandler;
        }

        private void RemoveHandlers()
        {
            view.EventClaimButtonClick -= ClaimClickHandler;
        }

        private void UpdateVip()
        {
            view.ShowVip(_gameIapManager.isSubscribed);
        }

        #endregion Private Methods

        #region Event Handlers
        private void ClaimClickHandler()
        {
            EventRankReached?.Invoke();
            Hide();
        } 

        private void UpRankHandler()
        {
            _metafarmData.SetRankRechedState();
        }
        #endregion
    }
}