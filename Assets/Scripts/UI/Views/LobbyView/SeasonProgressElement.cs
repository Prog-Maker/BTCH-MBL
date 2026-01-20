using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace StandaloneHumster
{
    public class SeasonProgressElement : MonoBehaviour
    {
        public Sprite[] levelIcons;

        public TMP_Text titleText;
        public RectTransform levelsContainer;
        public LevelProgressElement levelProgressElementPrefab;

        private readonly List<LevelProgressElement> _levelElements = new();

        public void InitSeason(string seasonName, int levelsCount)
        {
            titleText.text = seasonName;
            levelsContainer.DestroyChildren();
            _levelElements.Clear();
            for (int i = 0; i < levelsCount; i++)
            {
                var levelElement = Instantiate(levelProgressElementPrefab, levelsContainer);
                _levelElements.Add(levelElement);
            }
        }

        public void SetCurrentLevel(int currentlevel, int lastLevel)
        {
            for (int i = 0; i < _levelElements.Count; i++)
            {
                _levelElements[i].icon.sprite = GetLevelIcon(i, currentlevel, lastLevel);
            }
        }

        private Sprite GetLevelIcon(int level, int curentLevel, int lastLevel)
        {
            //Debug.Log($"GetLevelIcon: level = {level} curentLevel = {curentLevel} lastLevel = {lastLevel}");
            if (level == curentLevel)
            {
                return levelIcons[1]; //current
            }

            if (level <= lastLevel)
            {
                return levelIcons[0]; // completed
            }

            return levelIcons[2];
        }
    }
}