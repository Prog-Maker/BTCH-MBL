using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TopCore;
using UnityConstants;
using UnityEngine;

namespace StandaloneHumster
{
    [DefaultExecutionOrder(-9999)]
    public class GameManagerMaster : MonoBehaviour
    {
        public event Action EventPrepare;
        public event Action EventPrepareComplete;
        public event Action EventLobby;

        #region Inner Classes

        public class GameManagerModel
        {
            public GameState state { get; private set; }
            public Queue<UniTask> prepareGameQueue;

            public void SetState(GameState newState)
            {
                state = newState;
            }
        }

        public enum GameState
        {
            None = 0,
            Lobby = 1,
            Prepare = 2,
            Game = 3,
            Debriefing = 4
        }

        #endregion Inner Classes

        #region Public Variables

        public bool neverSleepWhilePlaing;
        public ScenesEnum gameScene;

        public GameManagerModel model = new();

        #endregion Public Variables

        #region Private Variables

        //

        #endregion Private Variables

        #region Getters / Setters

        //

        #endregion Getters / Setters

        #region Unity Calls

        //

        #endregion Unity Calls

        #region Call Events

        public void CallEventPrepare()
        {
            EventPrepare?.Invoke();
        }
        public void CallEventPrepareComplete()
        {
            EventPrepareComplete?.Invoke();
        }

        public void CallEventLobby()
        {
            TimeScaleWrapper.ResumeTime();
            EventLobby?.Invoke();
            model.SetState(GameState.Lobby);
        }

        #endregion Call Events
    }
}