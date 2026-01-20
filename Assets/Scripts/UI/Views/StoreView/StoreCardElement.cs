using TMPro;
using UnityEngine;

namespace StandaloneHumster
{
    public class StoreCardElement : MonoBehaviour
    {
        public TMP_Text infoText;
        public TMP_Text amountText;

        public void Init(string info, string amount)
        {
            infoText.text = info;
            amountText.text = amount;
        }
    }
}