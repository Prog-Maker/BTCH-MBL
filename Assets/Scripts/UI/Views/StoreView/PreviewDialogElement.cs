using System;
using StoreOffer;
using TMPro;
using TopCore.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class PreviewDialogElement : MonoBehaviour
    {
        public event Action<string> EventClaim;
        public SlidePanelElement slidePanel;
        public TMP_Text titleText;
        public TMP_Text infoText;
        public StoreCardElement[] cards;
        public Button claimButton;
        public Button closeButton;
        public TMP_Text claimButtonText;
        public GameObject buttonPanel;
        public StoreProductTimerUi storeProductTimerUi;
        private string _itemId;
        private string _timerName;

        private void OnEnable()
        {
            claimButton.onClick.AddListener(ClaimHandler);
            closeButton.onClick.AddListener(CloseHandler);
        }

        private void OnDisable()
        {
            claimButton.onClick.RemoveListener(ClaimHandler);
            closeButton.onClick.RemoveListener(CloseHandler);
        }


        public PreviewDialogElement Init(string itemId, string title, string info, (string, string)[] cardsInfo, string claimText)
        {
            _itemId = itemId;
            titleText.text = title;
            infoText.text = info;
            claimButtonText.text = claimText;

            for (int i = 0; i < cards.Length; i++)
            {
                if (cardsInfo.Length <= i)
                {
                    cards[i].gameObject.SetActive(false);
                    continue;
                }

                cards[i].Init(cardsInfo[i].Item1, cardsInfo[i].Item2);
                cards[i].gameObject.SetActive(true);
            }

            storeProductTimerUi.gameObject.SetActive(false);
            buttonPanel.gameObject.SetActive(true);
            _timerName = null;
            return this;
        }

        public PreviewDialogElement InitWithTimer(string itemId, string title, string info, (string, string)[] cardsInfo, string claimText, string timerName, StoreProductInfo storeProductInfo)
        {
            Init(itemId, title, info, cardsInfo, null);
            _timerName = timerName;

            storeProductTimerUi.UpdateTimerState(storeProductInfo);
            storeProductTimerUi.SetOnTimerComplete(TimerCompleteHandler);
            storeProductTimerUi.gameObject.SetActive(true);
            buttonPanel.gameObject.SetActive(false);
            return this;
            void TimerCompleteHandler()
            {
                Init(itemId, title, info, cardsInfo, claimText);
            }
        }



        public void Show(bool instant = false)
        {
            slidePanel.Show(instant);
        }

        public void Hide(bool instant = false)
        {
            slidePanel.Hide(instant);
        }

        private void ClaimHandler()
        {
            EventClaim?.Invoke(_itemId);
        }

        
        private void CloseHandler()
        {
            Hide();
        }


    }
}