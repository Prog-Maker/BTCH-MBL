using Anthill.Inject;
using TopCore;
using TopCore.UI;
using UnityEngine;

namespace TopCore
{
    public class DebugExecutor : MonoBehaviour
    {

#if UNITY_EDITOR
        public RectTransform startPoint;
        public RectTransform endPoint;
        [Inject] private Game _game;

        private void Awake()
        {
            this.InjectMono();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                Menu.Get<FlyingCoinsController>().SpawnCoins(10, startPoint, endPoint, CurrencyNameEnum.Money);
            }
        }

#endif
    }
}