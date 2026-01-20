using System;
using TopCore;
using UnityEngine;
namespace StandaloneHumster
{

    [CreateAssetMenu(menuName = "Data/Game/PromoCodes/PromoCodesData", fileName = "PromoCodesData")]
    public class PromoCodesData : SaveableScriptable
    {
        public string emptyCodeString = "*****-***-****-***";

        [SaveableField] [NonSerialized] public string[] promoCodes;

        public int currentPromoCodeIndex = -1;

        public void AddPromoCode(string promoCode)
        {
            string code = GetLastPromoCode();

            if (promoCode == null || promoCode == code)
            {
                return;
            }

            promoCodes = promoCodes.Add(promoCode);
            Save();
        }

        public string GetLastPromoCode()
        {
            return promoCodes.Length == 0 ? emptyCodeString : promoCodes[^1];
        }

        public bool TryGetNextPromoCode(out int promoCode)
        {
            if (currentPromoCodeIndex + 1 < promoCodes.Length)
            {
                promoCode = currentPromoCodeIndex + 1;
                return true;
            }

            promoCode = currentPromoCodeIndex;
            return false;
        }

        public bool TryGetPrivewPromoCode(out int promoCode)
        {
            if (currentPromoCodeIndex - 1 >= 0)
            {
                promoCode = currentPromoCodeIndex - 1;
                return true;
            }

            promoCode = currentPromoCodeIndex;
            return false;
        }
    }
}
