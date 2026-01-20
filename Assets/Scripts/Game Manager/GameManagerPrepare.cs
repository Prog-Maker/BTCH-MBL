using I2.Loc;
using TopCore;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class GameManagerPrepare : MonoBehaviour
    {
        public int compleCountsToHideTransition = 2;
        public float transitionHideDelay = 0.2f;
        public LocalizedString restoreGameDialogTitle;
        public LocalizedString restoreGameDialogText;
        private GameManagerMaster _gameManager;

        private int _completeCount;
        private void Awake()
        {
            _gameManager = GetComponent<GameManagerMaster>();
        }

        private void OnEnable()
        {
            _gameManager.EventPrepare += Prepare;
            _gameManager.EventPrepareComplete += PrepareCompleteHandler;
        }

        private void OnDisable()
        {
            _gameManager.EventPrepare -= Prepare;
            _gameManager.EventPrepareComplete -= PrepareCompleteHandler;
        }

        #region Event Handlers

        private void Prepare()
        {
            _gameManager.CallEventLobby();
        }

        private async void PrepareCompleteHandler()
        {
            _completeCount++;
            if (_completeCount >= compleCountsToHideTransition)
            {
                await UniTaskEx.Delay(transitionHideDelay, this);
                Menu.Get<TransitionController>().Hide();
            }
        }

        #endregion Event Handlers
    }
}