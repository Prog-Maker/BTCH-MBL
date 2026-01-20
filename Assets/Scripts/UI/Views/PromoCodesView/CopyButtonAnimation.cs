using DG.Tweening;
using I2.Loc;
using TMPro;
using TopCore;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class CopyButtonAnimation : MonoBehaviour
    {
        public Image copyButtonImage;
        [FormerlySerializedAs("copyButonSprites")] public Sprite[] butonSprites;
        public TMP_Text buttonText;
        public LocalizedString[] butonTexts;

        public TweenSettings copyButonScaleInTween;
        public TweenSettings copyButonScaleOutTween;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(ShowIconAnimation);
            copyButtonImage.sprite = butonSprites[0];
            if (buttonText != null)
            {
                buttonText.text = butonTexts[0];
            }
        }

        private void OnDisable()
        {
            _button.onClick.AddListener(ShowIconAnimation);
        }

        private void ShowIconAnimation()
        {
            copyButtonImage.transform.DOKill();
            copyButtonImage.transform.DoScale(Vector3.zero, copyButonScaleInTween).OnComplete(() =>
            {
                copyButtonImage.sprite = butonSprites[1];
                if (buttonText != null)
                {
                    buttonText.text = butonTexts[1];
                }
                copyButtonImage.transform.DoScale(Vector3.one, copyButonScaleOutTween);
            });
        }
    }
}