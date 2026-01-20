using Anthill.Inject;
using TopCore;
using TopCore.Audio;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class GameManagerLobby : MonoBehaviour
    {
        public string musicClipName = "main_theme";
        public float musicFadeDuration = 1f;
        public float musicVolume = 0.7f;
        public bool isLooped = true;

        [Inject] private GameManagerMaster _gameManager;
        [Inject] private LevelManager _levelManager;
        [Inject] private SoundManager _soundManager;

        private LobbyController _lobbyController;
        private NavigationController _navigationController;
        private TransitionController _transitionController;

        private void Awake()
        {
            AntInject.Inject(this);
            _lobbyController = Menu.Get<LobbyController>();
            _navigationController = Menu.Get<NavigationController>();
            _transitionController = Menu.Get<TransitionController>();
        }

        private void OnEnable()
        {
            _gameManager.EventLobby += MoveToLobby;
        }

        private void OnDisable()
        {
            _gameManager.EventLobby -= MoveToLobby;
        }

        private void MoveToLobby()
        {
            if (!_transitionController.isVisible)
            {
                _transitionController.Show(true);
            }

            if (_gameManager.neverSleepWhilePlaing)
            {
                Screen.sleepTimeout = SleepTimeout.SystemSetting;
            }

            ShowLobby();
        }

        private void ShowLobby()
        {
            _soundManager.PlayMusicClip(musicClipName, musicFadeDuration, isLooped, musicVolume);
            _lobbyController.Show();
            _navigationController.Show();
          
        }
    }
}