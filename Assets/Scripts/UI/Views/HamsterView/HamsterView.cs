using System;
using I2.Loc;
using StandaloneHumster;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class HamsterView : UIView
    {
        public event Action EventSettings;
        public event Action EventTutorial;
        public event Action EventRankUp;
        public event Action<bool> EventChangeLigue;
        public event Action EventPromo;

        #region Public Variables

        public Button settingsButton;
        public Button tutorialButton;
        public Button promoButton;
        public TweenSettings promoButtonAnimateTween;
        public Image playerIcon;
        public Image playerIconGlow;
        public TMP_Text rankText;

        [Header("Progress")]
        public LocalizedString rankPreffixPref;

        //public ProgressBarUI missionsProgress;
        public AdvancedProgressBar missionsProgress;

        [Header("Upgrade")]
        public GameObject upgradePanel;
        public GameObject maxRankPanel;
        public Button upgradeButton;

        [Header("Ligues")]
        public GameObject[] liguePanels;
        public TMP_Text ligueText;
        public TMP_Text reachRankText;
        public ArrowButton prevLigueButton;
        public ArrowButton nextLigueButton;
        public PaginationElement paginationElement;
        public int legauesCount = 11;

        #endregion Public Variables

        private RectTransform _promoButtonTransform;

        protected override void Awake()
        {
            base.Awake();
            _promoButtonTransform = promoButton.transform.GetComponent<RectTransform>();
        }

        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            ShowPromoButton(true, true);
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
        }

        public void UpdateView(int rank, string ligueName, Sprite rankIcon, Color glowColor, int missionsComplete, int missionsCount, int unclaimedMissions, bool isMaxRank)
        {
            for (int i = 0; i < liguePanels.Length; i++)
            {
                liguePanels[i].SetActive(i == 1);
            }

            ligueText.text = ligueName;
            rankText.text = $"{rankPreffixPref} {rank}";
            playerIcon.sprite = rankIcon;
            playerIconGlow.color = glowColor;

            missionsProgress.Prepare(missionsCount).SetValue(missionsComplete, unclaimedMissions);
            bool canRankUp = missionsComplete >= missionsCount || GameSettings.debugRankUp;

            upgradePanel.SetActive(canRankUp);
            upgradePanel.SetActive(true);
            missionsProgress.gameObject.SetActive(!canRankUp);
            upgradeButton.gameObject.SetActive(canRankUp);
            rankText.gameObject.SetActive(!canRankUp);
            maxRankPanel.SetActive(false);
            paginationElement.Init(legauesCount);
            if (isMaxRank)
            {
                rankText.gameObject.SetActive(false);
                upgradePanel.SetActive(true);
                maxRankPanel.SetActive(true);
                missionsProgress.gameObject.SetActive(false);
                upgradeButton.gameObject.SetActive(false);
            }
        }

        public void SetLeagueIndex(int index)
        {
            paginationElement.SetPage(index);
        }

        public void UpdateView(string ligueName, int liguePosition, Sprite rankIcon, Color glowColor, int ligueMinRank)
        {
            for (int i = 0; i < liguePanels.Length; i++)
            {
                liguePanels[i].SetActive(i == liguePosition + 1);
            }

            ligueText.text = ligueName;
            reachRankText.text = $"{ScriptLocalization.Labels.ReachRank} {ligueMinRank}";

            playerIcon.sprite = rankIcon;
            playerIconGlow.color = glowColor;
        }

        public void ShowPromoButton(bool value, bool instant)
        {
            if (value)
            {
                if (instant)
                {
                    _promoButtonTransform.anchoredPosition = Vector2.zero;
                }
                else
                {
                    _promoButtonTransform.DoAnchorPos(Vector2.zero, promoButtonAnimateTween);
                }
            }
            else
            {
                if (instant)
                {
                    _promoButtonTransform.anchoredPosition = promoButtonAnimateTween.value;
                }
                else
                {
                    _promoButtonTransform.DoAnchorPos(promoButtonAnimateTween.value, promoButtonAnimateTween);
                }
            }
        }

        public void EnableRankUpButton(bool value)
        {
            upgradeButton.interactable = value;
        }

        #region Private Methods

        private void AddHandlers()
        {
            settingsButton.onClick.AddListener(SettingsHandler);
            tutorialButton.onClick.AddListener(TutorialHandler);
            upgradeButton.onClick.AddListener(RankUpHandler);
            promoButton.onClick.AddListener(PromoHandler);
            prevLigueButton.EventClick += PrevLigueHandler;
            nextLigueButton.EventClick += NextLigueHandler;
        }

        private void RemoveHandlers()
        {
            settingsButton.onClick.RemoveListener(SettingsHandler);
            tutorialButton.onClick.RemoveListener(TutorialHandler);
            upgradeButton.onClick.RemoveListener(RankUpHandler);
            promoButton.onClick.RemoveListener(PromoHandler);
            prevLigueButton.EventClick -= PrevLigueHandler;
            nextLigueButton.EventClick -= NextLigueHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void SettingsHandler()
        {
            EventSettings?.Invoke();
        }

        private void TutorialHandler()
        {
            EventTutorial?.Invoke();
        }

        private void RankUpHandler()
        {
            EventRankUp?.Invoke();
        }

        private void PrevLigueHandler()
        {
            EventChangeLigue?.Invoke(false);
        }

        private void NextLigueHandler()
        {
            EventChangeLigue?.Invoke(true);
        }

        private void PromoHandler()
        {
            ShowPromoButton(false, false);
            EventPromo?.Invoke();
        }

        #endregion Event Handlers
    }
}