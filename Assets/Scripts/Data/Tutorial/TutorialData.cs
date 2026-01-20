using CodeBase.Types;
using System;
using I2.Loc;
using TopCore;
using UnityEngine;
using UnityEngine.Serialization;

namespace StandaloneHumster
{
    [CreateAssetMenu(menuName = "Data/Game/Tutorial/TutorialData")]
    public class TutorialData : SaveableScriptable
    {
        public bool showTutorial = true;
        
        [SaveableField]
        [NonSerialized]
        public bool isShowed = false;

        [NonSerialized]
        public int currentIndex = 0;

        [FormerlySerializedAs("TutorialSteps")]
        public TutorialStepData[] tutorialSteps;

        public TutorialType currentTutorialType = TutorialType.MineCrypto;

        public void ResetTutorial()
        {
            currentIndex = 0;
        }
        public void SetShowed()
        {
            isShowed = true;
            Save();
        }

        public void NextStep()
        {
            if (!IsLastStep())
            {
                currentIndex++;
            }
        }

        public void PrevStep()
        {
            if (currentIndex > 0)
            {
                currentIndex--;
            }
        }

        public bool IsLastStep()
        {
            return (currentIndex + 1) >= tutorialSteps.Length;
        }

        public TutorialStepData GetTutorialStepDataByIndex()
        {
            var step = tutorialSteps[currentIndex];
            return step;
        }


    }

    [System.Serializable]
    public class TutorialStepData
    {
        public TutorialType tutorialType;
        public Sprite sprite => GetSprite();
        public Sprite background => GetBackground();
        public LocalizedString spriteTerm;
        public LocalizedString backgroundTerm;
        public string titleId;
        public string descriptionId;

        public Sprite GetSprite()
        {
          return  LocalizationManager.GetTranslatedObjectByTermName<Sprite>(spriteTerm.mTerm);
        }

        public Sprite GetBackground()
        {
            return  LocalizationManager.GetTranslatedObjectByTermName<Sprite>(backgroundTerm.mTerm);
        }
    }
}
