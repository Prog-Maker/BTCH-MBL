using TMPro;
using TopCore.Store;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class ProductContentElement : MonoBehaviour
    {
        public Image contentImage;
        public TMP_Text countText;

        public ProductContentTypeEnum contentType { get; private set; }

        public void Prepare(ProductContentTypeEnum aContentType, Sprite sprite, string count)
        {
            contentType = aContentType;
            contentImage.sprite = sprite;
            countText.text = count;
        }
    }
}