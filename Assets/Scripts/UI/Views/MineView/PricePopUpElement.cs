using System.Collections;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    public class PricePopUpElement : MonoBehaviour
    {
        public float hideDelay = 3f;
        public CanvasGroup innerPanel;
        public TweenSettings scaleTween;
        public TweenSettings fadeTween;

        public PriceElement priceElementPrefab;
        public bool isVisible { get; private set; }

        private void Awake()
        {
            isVisible = true;
        }

        public void Show(GeneratorData.GeneratorCost[] prices, bool instant)
        {
            isVisible = true;
            innerPanel.transform.DestroyChildren();
            foreach (var price in prices)
            {
                var priceElement = Instantiate(priceElementPrefab, innerPanel.transform);
                bool hasBalance = GameWallet.HasCurrency(price.currency, price.cost);
                var icon = GameWallet.GetCurrencyIcon(price.currency);
                priceElement.Init(icon, price.cost.ToRoundedString(), hasBalance);
            }

            gameObject.SetActive(true);
            StopCoroutine(HideAfterDelay());
            StartCoroutine(HideAfterDelay());
        }

        public void Hide(bool instant = false)
        {
            isVisible = false;
            gameObject.SetActive(false);
        }

        private IEnumerator HideAfterDelay()
        {
            yield return new WaitForSeconds(hideDelay);
            Hide();
        }
    }
}