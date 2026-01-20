using System;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "ResearchPointsData", menuName = "Data/Game/Calculations/ResearchPointsData")]
    public class ResearchPointsData : ScriptableObject
    {
        #region Inner Classes

        [Serializable]
        public class IndustryResearchPoint
        {
            public string industryId;
            public int generationPerStep;
        }

        [Serializable]
        public class ResearchPointProgression
        {
            public int step;
            public EBigInteger stepProgression;

            public ResearchPointProgression(int step, EBigInteger stepProgression)
            {
                this.step = step;
                this.stepProgression = stepProgression;
            }
        }

        #endregion Inner Classes

        public IndustryResearchPoint[] industryResearchPoints;
        public ResearchPointProgression[] researchPointProgressions;

        public int GetResearchPointsPerStep(string industryId)
        {
            var industryResearchPoint = industryResearchPoints.FirstOrDefault(p => p.industryId == industryId);
            if (industryResearchPoint == null)
            {
                throw new NullReferenceException($"Industry {industryId} not found in industryResearchPoints.");
            }

            return industryResearchPoint.generationPerStep;
        }
        public EBigInteger GetMinResearchPointsInStep(int step)
        {
            return new EBigInteger(0);
            if (step <= 1)
            {
                return new EBigInteger(0);
            }
            var progression = GetResearchPointsByStep(step - 1);
            return progression.stepProgression;
        }

        public EBigInteger GetMaxResearchPointsInStep(int step)
        {
            var progression = GetResearchPointsByStep(step);
            return progression.stepProgression;
        }

#if UNITY_EDITOR
        [Button]
        public void FillTable()
        {
            var list = new List<ResearchPointProgression>();
            int step = 0;
            string bigIntText = "1";
            while (step < 100)
            {
                step++;
                bigIntText += "0";
                list.Add(new ResearchPointProgression(step, new EBigInteger(bigIntText)));
            }

            researchPointProgressions = list.ToArray();
        }
#endif
        public int GetMaxStep()
        {
            return researchPointProgressions.Max(r => r.step);
        }

        public ResearchPointProgression GetResearchPointsByStep(int step)
        {
            var progression = researchPointProgressions.FirstOrDefault(p => p.step == step);
            if (progression == null)
            {
                return researchPointProgressions[^1];
                throw new NullReferenceException($"Step {step} not found in researchPointProgressions (ResearchPointsData).");
            }

            return progression;
        }
    }
}