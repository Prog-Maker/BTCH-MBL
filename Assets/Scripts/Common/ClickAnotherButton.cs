using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class ClickAnotherButton : MonoBehaviour
    {
        public Button anotherButton;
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
            anotherButton.onClick.Invoke();
        }
    }
}