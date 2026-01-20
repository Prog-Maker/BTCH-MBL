using UnityEngine;

namespace StandaloneHumster
{
    public class HamsterCombarRegister : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                _ = PromoCodeService.GetPromoCode();
            }
        }
    }
}
