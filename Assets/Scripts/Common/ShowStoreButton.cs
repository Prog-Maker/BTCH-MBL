using TopCore.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class ShowStoreButton : MonoBehaviour
    {
        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(ClickHandler);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ClickHandler);
        }

        private void ClickHandler()
        {
            Menu.Get<StoreController>().SetTabIndex(1);
            Menu.Get<NavigationController>().SwitchTab(3);
        }
    }
}