using System;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    public class TutorialMaster : MonoBehaviour
    {
        public string debugTutorialName;
        public KeyCode debugHotKey = KeyCode.T;

        #region Events

        public event Action<string> EventForceStartTutorial;
        public event Action<string> EventTryStartTutorial;

        #endregion Events

        private void Update()
        {
            if (Input.GetKeyDown(debugHotKey))
            {
                CallEventForceStartTutorial(debugTutorialName);
            }
        }

        #region Call Events

        public void CallEventForceStartTutorial(string tutorialName)
        {
            EventForceStartTutorial?.Invoke(tutorialName);
        }

        public void CallEventTryStartTutorial(string tutorialName)
        {
            if (IsTutorialCompete(tutorialName))
            {
                return;
            }

            EventTryStartTutorial?.Invoke(tutorialName);
        }

        #endregion Call Events

        public void CompleteTutorial(string tutorialName)
        {
            var saveBox = SaveBoxLoader.Load();
            saveBox.completedTutorials = saveBox.completedTutorials.Add(tutorialName);
            SaveBoxLoader.Write(saveBox);
        }

        public bool IsTutorialCompete(string tutorialName)
        {
            return SaveBoxLoader.Load().completedTutorials.Contains(tutorialName);
        }
    }
}